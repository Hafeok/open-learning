using System.Globalization;
using Fundament.Domain.Curriculum;
using Fundament.Domain.Rdf;
using Varve.Rdf;

namespace Fundament.Domain.Content;

/// <summary>Everything that is published to the devices: the concepts and their modules.</summary>
public sealed class ContentPackage
{
    private readonly Dictionary<string, Entry> modules;

    private ContentPackage(ConceptGraph graph, IEnumerable<Entry> modules, IReadOnlyList<Dream> dreams)
    {
        Graph = graph;
        Dreams = dreams;
        this.modules = modules.ToDictionary(m => m.Summary.ConceptId);
    }

    // A module is read when it is opened, and then kept.
    private sealed record Entry(ModuleSummary Summary, Func<IEnumerable<string>> Recordings, Lazy<Module> Module);

    public ConceptGraph Graph { get; }

    /// <summary>Every module, read in full. That takes seconds in the browser, so the app uses <see cref="Summaries"/>.</summary>
    public IEnumerable<Module> Modules => modules.Values.Select(m => m.Module.Value);

    public IEnumerable<ModuleSummary> Summaries => modules.Values.Select(m => m.Summary);

    /// <summary>The names of the recordings the texts in the modules would have, each once.</summary>
    public IEnumerable<string> Recordings => modules.Values.SelectMany(m => m.Recordings()).Distinct();

    /// <summary>The names of the recordings the texts in the modules of these subjects would have.</summary>
    internal IEnumerable<string> RecordingsIn(Func<Subject, bool> isChosen) => modules.Values
        .Where(m => Graph.Contains(m.Summary.ConceptId) && isChosen(Graph[m.Summary.ConceptId].Subject))
        .SelectMany(m => m.Recordings());

    // The question is the first text in a module, so the index already has its hash.
    internal IEnumerable<string> QuestionRecordings => modules.Values.Select(m => m.Recordings().First());

    /// <summary>What a child can want to be, in the order they are shown. Empty when the content has none.</summary>
    public IReadOnlyList<Dream> Dreams { get; }

    /// <summary>Every text in the modules that the app can read aloud. Only the marks for languages are left.</summary>
    public IEnumerable<string> ModuleTexts => Modules.SelectMany(TextsOf).Distinct();

    internal static IEnumerable<string> TextsOf(Module module) => module.Steps.Select(s => s.Text)
        .Prepend(module.Question)
        .Concat(module.Tasks.SelectMany(t => new[] { t.Prompt, t.WhenCorrect, t.WhenWrong }))
        .Concat(module.Tasks.OfType<FillSentencesTask>().SelectMany(t => t.Sentences.Select(s => s.Whole)))
        .Concat(module.Tasks.OfType<EvidenceTask>().Where(t => !t.Passage.ReadAlone).SelectMany(t => t.Passage.Lines))
        .Concat(module.Tasks.OfType<SentenceTask>().Select(t => t.Heard))
        .Select(MarkedText.Spoken);

    /// <summary>Every text about the dreams that the app can read aloud.</summary>
    public IEnumerable<string> DreamTexts => Dreams.SelectMany(d => d.Texts).Select(MarkedText.Spoken).Distinct();

    /// <summary>The names of the buttons, said when a press rests on one.</summary>
    public IEnumerable<string> ButtonTexts => ButtonNames.In(this);

    /// <summary>Everything the app can read aloud: the modules, the dreams, the goals of the concepts, and the names of the buttons.</summary>
    public IEnumerable<string> SpokenTexts => ModuleTexts
        .Concat(DreamTexts)
        .Concat(Graph.Concepts.Select(c => c.Goal).OfType<string>().Select(MarkedText.Spoken))
        .Concat(ButtonTexts)
        .Distinct();

    /// <summary>The module that teaches the concept, or null when none is approved yet.</summary>
    public Module? ModuleFor(string conceptId) => modules.GetValueOrDefault(conceptId)?.Module.Value;

    /// <summary>What a card shows of the module, or null when none is approved yet. Costs nothing, unlike the module itself.</summary>
    public ModuleSummary? SummaryFor(string conceptId) => modules.GetValueOrDefault(conceptId)?.Summary;

    public bool HasModule(string conceptId) => modules.ContainsKey(conceptId);

    /// <summary>
    /// Reads the package from its Turtle files. They are parsed as one document, because blank node labels
    /// are only unique within a document. Their IRIs are checked by the tests, before they are published.
    /// </summary>
    public static ContentPackage Read(IEnumerable<string> turtleFiles) => Read(turtleFiles, []);

    /// <param name="turtleFiles">Files that are read now.</param>
    /// <param name="indexed">Modules that are in the index, each with the text of its files. They are read when they are opened.</param>
    public static ContentPackage Read(IEnumerable<string> turtleFiles, IEnumerable<(IndexedModule Module, IEnumerable<string> Texts)> indexed)
    {
        RdfGraph graph = RdfGraph.Parse(string.Join('\n', turtleFiles), validateIris: false);
        return new ContentPackage(
            ConceptGraph.Read(graph),
            graph.SubjectsOfType("Module").Select(t => ReadModule(graph, t))
                .Select(m => new Entry(ModuleSummary.Of(m), () => TextsOf(m).Select(Speech.NameOf), new Lazy<Module>(m)))
                .Concat(indexed.Select(i => new Entry(
                    i.Module.Summary,
                    () => i.Module.Recordings,
                    new Lazy<Module>(() => ReadModule(string.Join('\n', i.Texts), i.Module.Summary.ConceptId)))))
                .ToList(),
            graph.SubjectsOfType("Dream").Select(t => ReadDream(graph, t))
                .OrderBy(d => d.Order).ThenBy(d => d.Id, StringComparer.Ordinal).ToList());
    }

    private static Module ReadModule(string turtle, string conceptId)
    {
        RdfGraph graph = RdfGraph.Parse(turtle, validateIris: false);
        return ReadModule(graph, graph.SubjectsOfType("Module").Single(t => ConceptOf(graph, t) == conceptId));
    }

    private static string ConceptOf(RdfGraph graph, RdfTerm module) => graph.Objects(module, "teaches").First().LocalName()!;

    internal static Module ReadModule(RdfGraph graph, RdfTerm module) => new(
        ConceptOf(graph, module),
        graph.RequiredText(module, "question"),
        graph.List(module, "steps")
            .Select(s => new ExplanationStep(graph.Text(s, "figure"), graph.RequiredText(s, "text"))
            {
                Sources = ReadSources(graph, s),
                Mirror = graph.List(s, "cells").Count > 0 ? ReadMirror(graph, s) : null,
                KaleidoscopeAngle = graph.Text(s, "degrees") is { } degrees ? Number(degrees) : null,
                WordSheet = graph.Text(s, "word") is { } word ? new WordSheet(word, graph.Text(s, "sheet") == "clear") : null,
                Then = graph.List(s, "then").Select(t => t.LocalName()!).ToList(),
            })
            .ToList(),
        graph.List(module, "tasks").Select(t => ReadTask(graph, t)).ToList())
    {
        Templates = graph.List(module, "templates").Select(t => ReadTemplate(graph, t)).ToList(),
        Sizes = graph.List(module, "sizes").Select(s => Number(s.Value())).ToList(),
        Sources = ReadSources(graph, module),
    };

    private static Dream ReadDream(RdfGraph graph, RdfTerm dream) => new(
        dream.LocalName()!,
        graph.RequiredText(dream, "label"),
        graph.RequiredText(dream, "question"),
        graph.RequiredText(dream, "text"),
        graph.RequiredText(dream, "figure"),
        Number(graph.RequiredText(dream, "order")),
        graph.List(dream, "parts")
            .Select(p => new DreamPart(
                graph.RequiredText(p, "label"),
                graph.List(p, "uses")
                    .Select(u => new DreamUse(
                        graph.Objects(u, "concept").First().LocalName()!, graph.RequiredText(u, "text")))
                    .ToList()))
            .ToList())
    {
        Sources = ReadSources(graph, dream),
    };

    private static List<Source> ReadSources(RdfGraph graph, RdfTerm subject) => graph.List(subject, "sources")
        .Select(s => new Source(
            graph.RequiredText(s, "claim"),
            graph.RequiredText(s, "title"),
            graph.RequiredText(s, "url"),
            graph.Text(s, "read") is { } read ? DateOnly.Parse(read, CultureInfo.InvariantCulture) : null))
        .ToList();

    private static CalculationTemplate ReadTemplate(RdfGraph graph, RdfTerm template) => new(
        template.LocalName()!,
        graph.Objects(template, "exercises").First().LocalName()!,
        graph.RequiredText(template, "calculation"),
        graph.RequiredText(template, "prompt"),
        graph.RequiredText(template, "hint"),
        graph.RequiredText(template, "because"),
        graph.List(template, "numbers").ToDictionary(
            n => graph.RequiredText(n, "letter").Single(),
            n => new NumberRange(Number(graph.RequiredText(n, "from")), Number(graph.RequiredText(n, "to")))));

    private static MirrorBoard ReadMirror(RdfGraph graph, RdfTerm subject) => new(
        graph.List(subject, "cells").Select(r => r.Value()).ToList(),
        Enum.Parse<MirrorSide>(graph.RequiredText(subject, "side"), ignoreCase: true));

    private static int Number(string text) => int.Parse(text, CultureInfo.InvariantCulture);

    private static Numeral ReadNumeral(string text) =>
        Numeral.Parse(text) ?? throw new FormatException($"\"{text}\" is not a number");

    private static LearningTask ReadTask(RdfGraph graph, RdfTerm task)
    {
        string id = task.LocalName()!;
        string type = graph.Objects(task, Vocabulary.Type).First().LocalName()!;
        string concept = graph.Objects(task, "exercises").First().LocalName()!;
        string prompt = graph.RequiredText(task, "prompt");
        string hint = graph.RequiredText(task, "hint");
        string because = graph.RequiredText(task, "because");

        LearningTask read = type switch
        {
            "TryTask" => new TryTask(id, concept, prompt, hint, because),
            "BuildWordTask" => new BuildWordTask(
                id, concept, prompt, hint, because, graph.RequiredText(task, "word"), Texts("parts"), Texts("distractors")),
            "SplitWordTask" => new SplitWordTask(
                id, concept, prompt, hint, because, graph.RequiredText(task, "word"), Texts("parts")),
            "NumberTask" => new NumberTask(
                id, concept, prompt, hint, because, Written("answer"), graph.Text(task, "build"))
            {
                IsExact = graph.Text(task, "exact") == "true",
            },
            "GridTask" => new GridTask(id, concept, prompt, hint, because, Number(graph.RequiredText(task, "cells"))),
            "LineTask" => new LineTask(
                id, concept, prompt, hint, because, Written("answer"), Written("from"), Written("to"), Written("step"),
                Texts("marks").Select(ReadNumeral).ToList()),
            "PointTask" => new PointTask(
                id, concept, prompt, hint, because, Points("points"), Axis("across"), Axis("up"), Points("given")),
            "OrderTask" => new OrderTask(id, concept, prompt, hint, because, Texts("order")),
            "GearTask" => new GearTask(id, concept, prompt, hint, because, Texts("teeth").Select(Number).ToList()),
            "MirrorTask" => new MirrorTask(id, concept, prompt, hint, because, ReadMirror(graph, task)),
            "SortTask" => new SortTask(
                id, concept, prompt, hint, because, graph.List(task, "groups").Select(ReadGroup).ToList()),
            "MatchWordsTask" => new MatchWordsTask(
                id, concept, prompt, hint, because,
                graph.List(task, "pictures")
                    .Select(p => new WordPicture(graph.RequiredText(p, "word"), graph.RequiredText(p, "figure")))
                    .ToList(),
                Texts("distractors")),
            "FillSentencesTask" => new FillSentencesTask(
                id, concept, prompt, hint, because,
                graph.List(task, "sentences")
                    .Select(ReadGapSentence)
                    .ToList(),
                Texts("distractors")),
            "EvidenceTask" => new EvidenceTask(
                id, concept, prompt, hint, because, ReadPassage(graph.Objects(task, "passage").First()), Texts("evidence")),
            "MarkWordsTask" => new MarkWordsTask(id, concept, prompt, hint, because, Unmarked().Text) { Language = Unmarked().Language },
            "PunctuateTask" => new PunctuateTask(
                id, concept, prompt, hint, because, Unmarked().Text, graph.RequiredText(task, "mark")) { Language = Unmarked().Language },
            _ => throw new FormatException($"Unknown task type {type}"),
        };
        return read with { Figure = graph.Text(task, "figure"), Sources = ReadSources(graph, task) };

        // These tasks take the text apart, so the language is kept beside it.
        (string? Language, string Text) Unmarked() => MarkedText.Unwrap(graph.RequiredText(task, "text"));

        Numeral Written(string localName) => ReadNumeral(graph.RequiredText(task, localName));

        List<string> Texts(string localName) => graph.List(task, localName).Select(t => t.Value()).ToList();

        List<PlanePoint> Points(string localName) => Texts(localName)
            .Select(t => PlanePoint.Parse(t) ?? throw new FormatException($"\"{t}\" is not a point"))
            .ToList();

        PlaneAxis Axis(string localName) => Texts(localName).Select(ReadNumeral).ToList() is [var from, var to, var step]
            ? new(from, to, step, graph.Text(task, $"{localName}Name"))
            : throw new FormatException($"{id}: {localName} must be the first number, the last and the step");

        GapSentence ReadGapSentence(RdfTerm sentence)
        {
            (string? language, string text) = MarkedText.Unwrap(graph.RequiredText(sentence, "text"));
            return new(text, graph.RequiredText(sentence, "word"), graph.RequiredText(sentence, "figure"), language);
        }

        Passage ReadPassage(RdfTerm passage) => new(
            graph.List(passage, "lines").Select(l => l.Value()).ToList(), graph.Text(passage, "readAlone") == "true");

        SortGroup ReadGroup(RdfTerm group) => new(
            graph.RequiredText(group, "label"),
            graph.List(group, "cards")
                .Select(c => new PictureCard(
                    c.LocalName()!, graph.RequiredText(c, "label"), graph.RequiredText(c, "figure"))
                {
                    Source = graph.Text(c, "source"),
                })
                .ToList());
    }
}
