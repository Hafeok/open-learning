using System.Globalization;

namespace Fundament.Domain.Learning;

/// <summary>
/// Where a child is in each module, so the one who leaves in the middle comes back to the same step, the same task and the same
/// answer that is begun. It is kept on this device and is not an event: it says nothing about what the child can do.
/// </summary>
public sealed class Places
{
    /// <param name="Step">The step of the explanation the child was at last. Past the last step is the tasks after it.</param>
    /// <param name="From">The concept the child came down from for help. Null when it did not, or has been back.</param>
    /// <param name="Task">The task the child was at last.</param>
    /// <param name="Draft">What the child has put in at that task and not yet answered with.</param>
    /// <param name="IsReading">The child has gone to the explanation since it was at the task.</param>
    public sealed record Place(string Concept, int? Step = null, string? From = null, string? Task = null, string? Draft = null, bool IsReading = false);

    // The one the child was at last is the last one.
    private readonly List<Place> places = [];

    /// <summary>
    /// The concept to go on with: the one the child was last at, or the task it was getting help for. Null when nothing is kept.
    /// </summary>
    public string? Latest
    {
        get
        {
            string? latest = places.Count == 0 ? null : places[^1].Concept;
            HashSet<string> seen = [];
            while (latest is not null && seen.Add(latest) && Of(latest).From is { } from)
            {
                latest = from;
            }

            return latest;
        }
    }

    public Place Of(string concept) => places.Find(p => p.Concept == concept) ?? new Place(concept);

    public void Read(string concept, int step) => Put(Of(concept) with { Step = step, IsReading = true });

    /// <summary>The child is at a task. What it had begun on another one is gone.</summary>
    public void Try(string concept, string task) =>
        Put(Of(concept) is var place && place.Task == task ? place with { IsReading = false } : place with { Task = task, Draft = null, IsReading = false });

    public void Write(string concept, string? draft) => Put(Of(concept) with { Draft = draft });

    /// <summary>
    /// The child opens a module, perhaps to get help for a task in another one. Coming back to the task ends the help.
    /// True when the help is new, so the explanation is what the child needs.
    /// </summary>
    public bool Open(string concept, string? from)
    {
        for (int i = 0; i < places.Count; i++)
        {
            places[i] = places[i].From == concept ? places[i] with { From = null } : places[i];
        }

        if (from is null || from == concept || Of(concept).From == from)
        {
            return false;
        }

        Put(Of(concept) with { From = from });
        return true;
    }

    private void Put(Place place)
    {
        places.RemoveAll(p => p.Concept == place.Concept);
        places.Add(place);
    }

    public override string ToString() => string.Join(';', places.Select(p => string.Join('=', new[]
    {
        p.Concept, p.Step?.ToString(CultureInfo.InvariantCulture), p.From, p.Task, p.Draft is null ? null : "." + p.Draft, p.IsReading ? "1" : null,
    }.Select(part => Uri.EscapeDataString(part ?? "")))));

    /// <summary>Reads what <see cref="ToString"/> wrote. What cannot be read is left out.</summary>
    public static Places Parse(string? kept)
    {
        Places read = new();
        foreach (string[] parts in (kept ?? "").Split(';').Select(p => p.Split('=')))
        {
            if (parts.Select(Uri.UnescapeDataString).ToArray() is [{ Length: > 0 } concept, var step, var from, var task, var draft, var reading])
            {
                read.Put(new Place(
                    concept,
                    int.TryParse(step, NumberStyles.None, CultureInfo.InvariantCulture, out int at) ? at : null,
                    from.Length > 0 ? from : null,
                    task.Length > 0 ? task : null,
                    draft.Length > 0 ? draft[1..] : null,
                    reading == "1"));
            }
        }

        return read;
    }
}
