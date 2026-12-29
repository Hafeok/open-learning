using System.Diagnostics.CodeAnalysis;
using Fundament.Design;
using Fundament.Domain.Content;
using Fundament.Domain.Curriculum;
using Fundament.Domain.Elements;
using Fundament.Domain.Learning;
using Fundament.Domain.Rdf;
using Fundament.Domain.Tree;
using Varve.Store.Browser;
using Varve.Store.Browser.Model;

namespace Fundament.App.Services;

public enum ContentCheck
{
    Checking,
    UpToDate,

    /// <summary>New content is on the device and is used from the next screen.</summary>
    Ready,

    /// <summary>No network, or the host did not answer.</summary>
    Unreachable,

    /// <summary>The published content is broken, or it needs a newer app.</summary>
    Rejected,
}

/// <summary>The content, this device's log, and who is using the app now.</summary>
public sealed class AppState(ContentLibrary library, Device device, TimeProvider clock, ILogger<AppState> logger) : IFigures
{
    private readonly Dictionary<string, Progress> progress = [];
    private readonly Dictionary<string, string> names = [];
    private readonly Dictionary<string, Choices> choices = [];
    private readonly Dictionary<string, int?> ages = [];
    private readonly Dictionary<string, ConceptGraph> graphs = [];
    private readonly Dictionary<string, Places> places = [];
    private readonly Dictionary<string, string> figures = [];
    private readonly TaskCompletionSource hasReadSilent = new();
    private HashSet<string>? silent; // Null until an adult has chosen.
    private LoadedContent? content;
    private LoadedContent? update;
    private IProgressStore? store;

    /// <summary>The profiles on this device. A new device has one, and the parents add the others.</summary>
    public IReadOnlyList<string> ProfilesHere { get; private set; } = [];

    public string? Profile { get; set; }

    private bool isOpening = true;

    /// <summary>Whether the front page is shown for the first time since the app was opened. True only once.</summary>
    public bool TakeOpening()
    {
        bool was = isOpening;
        isOpening = false;
        return was;
    }

    /// <summary>How the check for new content went.</summary>
    public ContentCheck ContentCheck { get; private set; }

    public event Action? ContentChecked;

    /// <summary>How far the device is with new content, in files. All is 0 until there is some.</summary>
    public (int Done, int All) UpdateFiles => library.UpdateFiles;

    /// <summary>How many of the figures, recordings and species this device wants are here. All is 0 until it is counted.</summary>
    public (int Done, int All) RestFiles => library.RestFiles;

    public bool IsFetchingRest => library.IsFetchingRest;

    public event Action? FilesFetched
    {
        add => library.FilesFetched += value;
        remove => library.FilesFetched -= value;
    }

    /// <summary>Whether the content is read. What is left of the start is the log and the settings.</summary>
    public bool IsContentOpen => content is not null;

    public event Action? ContentOpened;

    public string ContentVersion => Content.Version;

    public ContentPackage Package => Content.Package;

    /// <summary>The animals and how they are related, or null when the content has no tree.</summary>
    public AnimalTree? Tree => Content.Tree;

    /// <summary>The periodic table, or null when the content has none.</summary>
    public SubstanceTable? Elements => Content.Elements;

    /// <summary>The concepts the chosen profile is old enough for. Everything the child sees comes from here.</summary>
    public ConceptGraph Graph => GraphOf(Profile ?? throw new InvalidOperationException("No profile is chosen"));

    /// <summary>The progress of the chosen profile.</summary>
    public Progress Progress => ProgressOf(Profile ?? throw new InvalidOperationException("No profile is chosen"));

    private LoadedContent Content => content ?? throw new InvalidOperationException("The app is not started");

    private IProgressStore Store => store ?? throw new InvalidOperationException("The app is not started");

    public async Task StartAsync()
    {
        if (content is null)
        {
            // What is on the device opens at once, with or without a network. Only the first time must wait.
            content = await library.OpenCachedAsync();
            Task check = CheckContentAsync(isFirst: content is null);
            if (content is null)
            {
                await check;
            }
        }

        ContentOpened?.Invoke();
        await device.StartAsync();
        silent = (await device.ReadSilentSubjectsAsync())?.ToHashSet();
        library.Unwanted = Unwanted(Content);
        hasReadSilent.TrySetResult();
        BrowserStorage storage = await BrowserStorage.OpenIndexedDbAsync(
            new BrowserDatasetName("fundament/progress"), new BrowserStorageOptions { Clock = clock });
        try
        {
            store = await VarveProgressStore.OpenAsync(storage, clock);
        }
        catch
        {
            await storage.DisposeAsync();
            throw;
        }

        // Every device once showed three profiles and kept no list, so one that was set up then is found by its settings.
        IReadOnlyList<string> found = await device.ReadProfilesAsync() ?? await device.FindProfilesWithSettingsAsync();
        List<string> profiles = [];
        foreach (string profile in found)
        {
            profiles.Add(Profiles.IsNumbered(profile) ? await MakeUniqueAsync(profile) : profile);
        }

        profiles.AddRange(ProfilesInLog());
        await TakeOldSettingsAsync(profiles.Where(Profiles.IsUnique).Distinct());
        await KeepProfilesAsync(profiles.Any(Profiles.IsUnique) ? profiles : [Profiles.New()]);
    }

    // The settings under the number stay, so nothing is lost if this is interrupted.
    private async Task<string> MakeUniqueAsync(string numbered)
    {
        string id = Store.NumberedProfiles.GetValueOrDefault(numbered) ?? Profiles.Unique(device.Id, numbered);
        await device.AddSettingsAsync(id, await device.ReadSettingsAsync(numbered, [.. Backup.SettingNames, .. Choices.OldSettings]));
        return id;
    }

    // The child's choices were settings until 2026-12-23. The settings stay, so nothing is lost if this is interrupted.
    private async Task TakeOldSettingsAsync(IEnumerable<string> profiles)
    {
        List<LearningEvent> old = [];
        foreach (string profile in profiles)
        {
            old.AddRange(Choices.FromSettings(profile, device.Id, await device.ReadSettingsAsync(profile, Choices.OldSettings)));
        }

        await Store.AppendAsync(Choices.WithoutOutdated(old, Store.ReadAll()));
    }

    /// <summary>Adds an empty profile and returns its id.</summary>
    public async Task<string> AddProfileAsync()
    {
        string added = Profiles.New();
        await KeepProfilesAsync(ProfilesHere.Append(added));
        return added;
    }

    private IEnumerable<string> ProfilesInLog() => Store.ReadAll().Select(e => e.Profile);

    private async Task KeepProfilesAsync(IEnumerable<string> profiles)
    {
        IReadOnlyList<string> kept = [.. profiles.Where(Profiles.IsUnique).Distinct()];
        foreach (string profile in kept)
        {
            names[profile] = await device.ReadNameAsync(profile) ?? "";
            ages[profile] = await device.ReadAgeAsync(profile);
            places[profile] = await device.ReadPlacesAsync(profile);
        }

        await device.WriteProfilesAsync(kept);
        ProfilesHere = kept;
    }

    /// <summary>Takes new content into use. Called between two screens, so a task never changes while the child solves it.</summary>
    public void SwitchToNewContent()
    {
        if (update is null)
        {
            return;
        }

        content = update;
        update = null;
        graphs.Clear();
        figures.Clear();
        progress.Clear();
        ContentCheck = ContentCheck.UpToDate;
    }

    private async Task CheckContentAsync(bool isFirst)
    {
        try
        {
            LoadedContent? fetched = await library.FetchUpdateAsync();
            if (isFirst)
            {
                content = fetched;
            }
            else
            {
                update = fetched;
            }

            ContentCheck = update is null ? ContentCheck.UpToDate : ContentCheck.Ready;
        }
        catch (Exception e) when (!isFirst)
        {
            logger.LogWarning(e, "The content was not updated");
            ContentCheck = e is ContentRejectedException ? ContentCheck.Rejected : ContentCheck.Unreachable;
        }

        ContentChecked?.Invoke();

        // Not awaited: the first visit waits for this check, and it must not wait for every figure and recording. It handles its own errors.
        _ = FetchTheRestAsync(update ?? content);
    }

    // Also when the content is not new: the last visit may have ended before every file was fetched.
    private async Task FetchTheRestAsync(LoadedContent? newest)
    {
        try
        {
            if (newest is not null && ContentCheck != ContentCheck.Unreachable)
            {
                await hasReadSilent.Task; // Before it, a recording nobody wants here could be fetched.
                library.Unwanted = Unwanted(newest);
                await library.FetchTheRestAsync(newest);
            }
        }
        catch (Exception e)
        {
            logger.LogWarning(e, "Not every figure, recording or species was fetched");
        }
    }

    public Progress ProgressOf(string profile)
    {
        if (!progress.TryGetValue(profile, out Progress? projected))
        {
            progress[profile] = projected = new Progress(GraphOf(profile), profile, Store.ReadAll());
        }

        return projected;
    }

    public ConceptGraph GraphOf(string profile)
    {
        if (!graphs.TryGetValue(profile, out ConceptGraph? graph))
        {
            graphs[profile] = graph = Package.Graph.ForAge(ages[profile]);
        }

        return graph;
    }

    /// <summary>The subject a look-up such as the tree of the animals belongs to: the one most of the concepts that lead to it are in.</summary>
    public Subject? SubjectOf(IEnumerable<string> concepts) =>
        concepts.Where(Graph.Contains).CountBy(c => Graph[c].Subject).OrderByDescending(s => s.Value).ThenBy(s => s.Key.Order).FirstOrDefault().Key;

    /// <summary>The whole module. Reading one takes a moment, so what only needs its card uses <see cref="SummaryFor"/>.</summary>
    public Module? ModuleFor(string concept) => Graph.Contains(concept) ? Package.ModuleFor(concept) : null;

    /// <summary>What a card shows of the module.</summary>
    public ModuleSummary? SummaryFor(string concept) => Graph.Contains(concept) ? Package.SummaryFor(concept) : null;

    public bool HasModule(string concept) => Graph.Contains(concept) && Package.HasModule(concept);

    /// <summary>What the chosen profile last chose to answer with. The child's choice, never the platform's.</summary>
    public AnswerForm AnswerForm => ChoicesOf(Profile!).Form;

    public Task ChooseFormAsync(AnswerForm form) => form == AnswerForm
        ? Task.CompletedTask
        : AppendAsync(new AnswerFormChosen(Guid.NewGuid(), Profile!, clock.GetUtcNow(), device.Id, form));

    private Choices ChoicesOf(string profile)
    {
        if (!choices.TryGetValue(profile, out Choices? chosen))
        {
            choices[profile] = chosen = new Choices(profile, Store.ReadAll());
        }

        return chosen;
    }

    /// <summary>
    /// How large the chosen profile last chose the numbers of a concept. The smallest until the child chooses, and 0
    /// when its module has no sizes.
    /// </summary>
    public int SizeFor(string concept)
    {
        IReadOnlyList<int> offered = ModuleFor(concept)?.Sizes ?? [];
        int chosen = ChoicesOf(Profile!).Size(concept);

        // New content can offer other sizes than the one the child chose.
        return offered.LastOrDefault(s => s <= chosen, offered.FirstOrDefault());
    }

    public Task ChooseSizeAsync(string concept, int size) => size == ChoicesOf(Profile!).Size(concept)
        ? Task.CompletedTask
        : AppendAsync(new NumberSizeChosen(Guid.NewGuid(), Profile!, clock.GetUtcNow(), device.Id, concept, size));

    public int? AgeOf(string profile) => ages[profile];

    public async Task SetAgeAsync(string profile, int? age)
    {
        await device.WriteAgeAsync(profile, age);
        ages[profile] = age;
        graphs.Remove(profile);
        progress.Remove(profile);
    }

    /// <summary>Finds a branch, after reading its species if they are not here yet. Without them, the chosen animals remain.</summary>
    public async Task<Taxon?> FindTaxonAsync(string path)
    {
        LoadedContent from = Content;
        if (from.Tree?.MissingFile(path) is { } file)
        {
            try
            {
                from.Tree.AddSpecies(file, await library.ReadSpeciesAsync(from, file));
            }
            catch (Exception e) when (e is HttpRequestException or ContentRejectedException)
            {
                logger.LogWarning(e, "The species in {File} could not be read", file);
            }
        }

        return from.Tree?.Find(path);
    }

    public bool HasFigure([NotNullWhen(true)] string? figure) => figure is not null && Content.Figures.ContainsKey(figure);

    /// <summary>A figure that has been shown or prepared before, or null when it must be read first.</summary>
    public string? FigureInMemory(string? figure) => figure is null ? null : figures.GetValueOrDefault(figure);

    /// <summary>Reads a figure, or returns null when there is none or it cannot be fetched.</summary>
    public async Task<string?> ReadFigureAsync(string? figure)
    {
        if (!HasFigure(figure))
        {
            return null;
        }

        if (FigureInMemory(figure) is { } read)
        {
            return read;
        }

        LoadedContent from = Content;
        try
        {
            string? markup = await library.ReadFigureAsync(from, figure);
            if (markup is not null && from == content)
            {
                figures[figure] = markup;
            }

            return markup;
        }
        catch (Exception e) when (e is HttpRequestException or ContentRejectedException)
        {
            logger.LogWarning(e, "The figure {Figure} could not be read", figure);
            return null;
        }
    }

    /// <summary>Reads the figures of a module, so each is there at once when the child gets to it.</summary>
    public Task PrepareFiguresAsync(Module module) => Task.WhenAll(module.Figures.Distinct().Select(ReadFigureAsync));

    /// <summary>The recording of a text, or null when none is published, or an adult chose not to have it here.</summary>
    public Recording? RecordingOf(string text) =>
        Content.Speech.TryGetValue(Speech.PathOf(text), out ManifestFile? file) && !library.Unwanted.Contains(file.Sha256)
            ? new(file)
            : null;

    /// <summary>The subjects with recordings in their modules, and how many bytes those take up.</summary>
    public IReadOnlyList<(Subject Subject, long Size)> SpeechSizes() =>
        [.. Package.Graph.Subjects
            .Select(s => (s, Content.SpeechOnlyIn(new HashSet<string> { s.Id }).Sum(f => f.Size)))
            .Where(s => s.Item2 > 0)];

    /// <summary>Whether this device has the recordings in the modules of a subject.</summary>
    public bool HasSpeechIn(string subject) => !SilentIn(Content).Contains(subject);

    /// <summary>Whether the recordings in the modules wait for an adult to choose them. They do where the site is open to all.</summary>
    public bool SpeechWaitsForChoice => silent is null && Content.SpeechIsChosen;

    /// <summary>Chooses whether the modules of some subjects have recordings here. Without, they are removed, and they can be fetched again.</summary>
    public async Task ChooseSpeechAsync(IReadOnlyCollection<string> subjects, bool isWanted)
    {
        silent = [.. SilentIn(Content)];
        if (isWanted)
        {
            silent.ExceptWith(subjects);
        }
        else
        {
            silent.UnionWith(subjects);
        }

        await device.WriteSilentSubjectsAsync(silent);
        LoadedContent newest = update ?? Content;
        library.Unwanted = Unwanted(newest);
        if (isWanted)
        {
            _ = FetchTheRestAsync(newest); // Not awaited: it can take minutes, and it handles its own errors.
        }
        else
        {
            await library.RemoveUnwantedAsync();
        }
    }

    private HashSet<string> Unwanted(LoadedContent from) =>
        SilentIn(from) is { Count: > 0 } subjects ? from.SpeechOnlyIn(subjects).Select(f => f.Sha256).ToHashSet() : [];

    // Until an adult has chosen, a device has all of it, or none of it where the site says that it must be chosen.
    private HashSet<string> SilentIn(LoadedContent from) =>
        silent ?? (from.SpeechIsChosen ? from.Package.Graph.Subjects.Select(s => s.Id).ToHashSet() : []);

    /// <summary>How many of the texts in the modules have a recording.</summary>
    public (int Recorded, int All) SpeechCoverage()
    {
        string[] recordings = Package.Recordings.ToArray();
        return (recordings.Count(r => Content.Speech.ContainsKey(Speech.PathOfName(r))), recordings.Length);
    }

    public string NameOf(string profile) =>
        names[profile] is { Length: > 0 } name ? name : $"Profil {ProfilesHere.Index().First(p => p.Item == profile).Index + 1}";

    public async Task RenameAsync(string profile, string name)
    {
        names[profile] = name.Trim();
        await device.WriteNameAsync(profile, names[profile]);
    }

    /// <summary>The animal and shape on the child's door. The child chooses them alone, and they tell nothing about the child.</summary>
    public ProfileMark MarkOf(string profile)
    {
        ProfileMark chosen = ProfileMark.Parse(ChoicesOf(profile).Mark);
        return chosen with
        {
            Shape = chosen.Shape ?? ProfileMark.Shapes[Math.Max(0, ProfilesHere.ToList().IndexOf(profile)) % ProfileMark.Shapes.Count],
        };
    }

    public Task ChooseMarkAsync(ProfileMark mark) => mark.ToString() == ChoicesOf(Profile!).Mark
        ? Task.CompletedTask
        : AppendAsync(new MarkChosen(Guid.NewGuid(), Profile!, clock.GetUtcNow(), device.Id, mark.ToString()));

    public async Task AnswerAsync(LearningTask task, string answer)
    {
        await AppendAsync(task is TryTask
            ? new AttemptCompleted(Guid.NewGuid(), Profile!, clock.GetUtcNow(), device.Id, task.Id, task.ConceptId)
            : new TaskAnswered(
                Guid.NewGuid(), Profile!, clock.GetUtcNow(), device.Id, task.Id, task.ConceptId, answer, task.IsCorrect(answer)));
    }

    public Task ChooseGoalAsync(string concept) => AppendAsync(new GoalChosen(
        Guid.NewGuid(), Profile!, clock.GetUtcNow(), device.Id, concept));

    public Task ChooseDreamAsync(string dream) => AppendAsync(new DreamChosen(
        Guid.NewGuid(), Profile!, clock.GetUtcNow(), device.Id, dream));

    /// <summary>What a child can want to be, with the uses the chosen profile is old enough for.</summary>
    public IReadOnlyList<Dream> Dreams => [.. Package.Dreams.Select(d => d.In(Graph))];

    /// <summary>What the chosen profile wants to be, or null.</summary>
    public Dream? Dream => DreamOf(Profile!);

    public Dream? DreamOf(string profile) =>
        Package.Dreams.FirstOrDefault(d => d.Id == ProgressOf(profile).Dream)?.In(GraphOf(profile));

    public Task SetLevelAsync(string profile, string subject, string stage) => AppendAsync(new SubjectLevelSet(
        Guid.NewGuid(), profile, clock.GetUtcNow(), device.Id, subject, stage));

    /// <summary>Where the child was in a module, so the way back from a foundation leads to the same task. Not worth an event.</summary>
    public Places.Place PlaceIn(string concept) => places[Profile!].Of(concept);

    /// <summary>The concept with the task the child came down from for help, or null.</summary>
    public string? CameFrom(string concept) => PlaceIn(concept).From is { } from && HasModule(from) ? from : null;

    /// <summary>The child opens a module. True when it is to get help for a task in another one.</summary>
    public bool OpenModule(string concept, string? from)
    {
        bool isForHelp = places[Profile!].Open(concept, from is not null && HasModule(from) ? from : null);
        _ = KeepPlacesAsync();
        return isForHelp;
    }

    public Task RememberTaskAsync(string concept, string task)
    {
        places[Profile!].Try(concept, task);
        return KeepPlacesAsync();
    }

    /// <summary>The child is at a step of the explanation, or past the last one.</summary>
    public Task RememberStepAsync(string concept, int step)
    {
        places[Profile!].Read(concept, step);
        return KeepPlacesAsync();
    }

    /// <summary>What the child has put in and not yet answered with. It is there again after a look at the explanation or a step down.</summary>
    public string? DraftOf(LearningTask task) =>
        PlaceIn(task.ConceptId) is { Draft: { } draft } place && place.Task == task.Id && task.CanShow(draft) ? draft : null;

    public Task RememberDraftAsync(LearningTask task, string? answer)
    {
        places[Profile!].Write(task.ConceptId, answer);
        return KeepPlacesAsync();
    }

    private Task KeepPlacesAsync() => device.WritePlacesAsync(Profile!, places[Profile!]);

    // Reading counts as well as answering. A backup brings no places along, so there the last answer tells.
    private string? Latest => places[Profile!].Latest is { } read && Graph.Contains(read) ? read : Progress.Latest;

    /// <summary>
    /// What the child can go on with: concepts with a module that the child does not have yet. Towards the goal if there
    /// is one, then towards what the child wants to be, and then everything, so no road ends in nothing.
    /// </summary>
    public IEnumerable<string> ToDo() =>
        new[]
            {
                Progress.Goal is { } goal ? Progress.PathTo(goal) : [],
                Dream is { } dream ? Progress.PathTo(dream.Uses.Select(u => u.ConceptId)) : [],
                Graph.Concepts.Select(c => c.Id),
            }
            .Select(CanGoOnWith)
            .FirstOrDefault(c => c.Count > 0) ?? [];

    private List<string> CanGoOnWith(IEnumerable<string> concepts) =>
        [.. concepts
            .Where(c => HasModule(c) && Progress.State(c) is ConceptState.Open or ConceptState.Later)
            .OrderBy(c => Progress.State(c) == ConceptState.Open ? 0 : 1)
            .ThenBy(Graph.Depth)
            .ThenBy(c => c, StringComparer.Ordinal)];

    /// <summary>
    /// The one thing to go on with: where the child left off, and once that is mastered or tried, what it carries. The one who comes
    /// back should not have to look for the child's place.
    /// </summary>
    public string? Onward() => OnwardFrom(Latest);

    /// <summary>What to go on with for the child who has no task left in a concept.</summary>
    public string? OnwardAfter(string concept) => CameFrom(concept) ?? NextFrom(concept);

    private string? OnwardFrom(string? latest) =>
        latest is not null && HasModule(latest) && Progress.State(latest) is ConceptState.Open or ConceptState.Later ? latest : NextFrom(latest);

    private string? NextFrom(string? latest)
    {
        // In the order the screen for a mastered concept shows them, so the two point the same way.
        List<string> toDo = [.. ToDo().Where(c => c != latest)];
        return (latest is null ? [] : Graph.Carries(latest))
            .FirstOrDefault(c => toDo.Contains(c) && Progress.State(c) == ConceptState.Open)
            ?? toDo.OrderByDescending(c => Progress.Laid(c) > 0).FirstOrDefault();
    }

    /// <summary>
    /// One concept to ask about in each subject with modules: the first of its next steps. In a subject the child has mastered, it is
    /// the last of them.
    /// </summary>
    public IReadOnlyList<(Subject Subject, string Concept)> Questions()
    {
        ILookup<Subject, Concept> ready = Ready.ToLookup(c => c.Subject);
        List<string> first = First();
        return [.. Graph.Subjects.Where(ready.Contains).Select(s =>
            (s, NextSteps(ready[s], 1, first).FirstOrDefault() ?? ready[s].MaxBy(c => Graph.Depth(c.Id))!.Id))];
    }

    /// <summary>
    /// The next few of some concepts with a module, in the order to take them. The one to go on with comes first, then what leads to a
    /// goal, then what the child has begun, and then the lowest stage. Each can be begun once those before it are done.
    /// </summary>
    public IReadOnlyList<string> NextSteps(IEnumerable<Concept> among, int count) => NextSteps(among, count, First());

    private IReadOnlyList<string> NextSteps(IEnumerable<Concept> among, int count, List<string> first)
    {
        List<string> wanted = [.. among
            .Where(c => IsMissing(c.Id))
            .OrderBy(c => first.IndexOf(c.Id) is >= 0 and var place ? place : int.MaxValue)
            .ThenByDescending(c => Progress.Laid(c.Id) > 0)
            .ThenBy(c => c.Strand?.IsGround != true)
            .ThenBy(c => c.Stage?.Order ?? int.MaxValue)
            .ThenBy(c => Graph.Depth(c.Id))
            .ThenBy(c => c.Id, StringComparer.Ordinal)
            .Select(c => c.Id)];

        // Where the child left off stays first, also when it stands on something the child passed over.
        string[] begun = wanted.Count > 0 && wanted[0] == Latest ? [wanted[0]] : [];
        return [.. begun, .. Graph.InLine(wanted.Except(begun), c => IsMissing(c) && !begun.Contains(c), count - begun.Length)];
    }

    // Without a goal, only the one thing to go on with is ahead of the order in the subject itself.
    private List<string> First() =>
        [.. new[] { Onward() }.OfType<string>().Concat(Progress.Goal is null && Dream is null ? [] : ToDo()).Distinct()];

    private bool IsMissing(string concept) => HasModule(concept) && !Progress.State(concept).IsCarrying();

    /// <summary>The concepts with a module. The others are only on the map so far.</summary>
    public IEnumerable<Concept> Ready => Graph.Concepts.Where(c => HasModule(c.Id));

    /// <summary>
    /// Whether nothing the child could do first is left. What it stands on may still be only on the map, and the child should not
    /// have to wait for that.
    /// </summary>
    public bool CanBegin(string concept) => Graph.Foundation(concept)
        .All(c => !IsMissing(c));

    /// <summary>A random concept the child can go on with, for the one who wants to explore.</summary>
    public string? Surprise()
    {
        string[] candidates = Ready.Select(c => c.Id)
            .Where(c => Progress.State(c) is ConceptState.Open or ConceptState.Later)
            .ToArray();
        return candidates.Length == 0 ? null : Random.Shared.GetItems(candidates, 1)[0];
    }

    public async Task ExportAsync()
    {
        string date = clock.GetLocalNow().ToString("yyyy-MM-dd");
        Dictionary<string, IReadOnlyDictionary<string, string>> settings = [];
        foreach (string profile in ProfilesHere)
        {
            settings[profile] = await device.ReadSettingsAsync(profile, Backup.SettingNames);
        }

        await device.ExportAsync($"fundament-{date}.ttl", new Backup(Store.ReadAll(), settings).ToTurtle(), date);
    }

    /// <summary>
    /// Adds what a file holds and this device does not: events, whole profiles, and settings nobody chose here.
    /// Returns how many events were new, and the new profiles.
    /// </summary>
    public async Task<(int Events, IReadOnlyList<string> Profiles)> ImportAsync(string turtle)
    {
        Backup backup = Backup.Parse(turtle);
        IReadOnlyList<string> before = ProfilesHere;
        bool wasUntouched = before.Count == 1 && !ProfilesInLog().Contains(before[0])
            && (await device.ReadSettingsAsync(before[0], Backup.SettingNames)).Count == 0;

        int added = await Store.AppendAsync(Choices.WithoutOutdated(backup.Events, Store.ReadAll()));
        foreach ((string profile, IReadOnlyDictionary<string, string> settings) in backup.Settings)
        {
            await device.AddSettingsAsync(profile, settings);
        }

        string[] all = [.. before.Concat(ProfilesInLog()).Concat(backup.Settings.Keys).Distinct()];
        string[] fresh = [.. all.Except(before)];

        // A new device has an empty profile only so that there is one. It gives way to the first real one.
        bool isReplaced = wasUntouched && fresh.Length > 0;
        await KeepProfilesAsync(isReplaced ? fresh : all);
        if (isReplaced)
        {
            Profile = null;
        }

        // An age can have come along, and it decides what is in the graph.
        graphs.Clear();
        progress.Clear();
        choices.Clear();
        return (added, fresh);
    }

    private async Task AppendAsync(LearningEvent learningEvent)
    {
        await Store.AppendAsync([learningEvent]);
        progress.Remove(learningEvent.Profile);
        choices.Remove(learningEvent.Profile);
    }
}
