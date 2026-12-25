using Fundament.Domain.Curriculum;

namespace Fundament.Domain.Content;

/// <summary>What someone in the job does with one concept.</summary>
public sealed record DreamUse(string ConceptId, string Text);

/// <summary>A side of the job, such as the car and the track.</summary>
public sealed record DreamPart(string Label, IReadOnlyList<DreamUse> Uses);

/// <summary>
/// Something a child wants to be, such as a racing driver. It teaches nothing itself: it says what each concept is for,
/// so it frames the modules without changing what they stand on.
/// </summary>
public sealed record Dream(string Id, string Label, string Question, string Text, string Figure, int Order, IReadOnlyList<DreamPart> Parts)
{
    /// <summary>What the facts about the job rest on.</summary>
    public IReadOnlyList<Source> Sources { get; init; } = [];

    public IEnumerable<DreamUse> Uses => Parts.SelectMany(p => p.Uses);

    public IEnumerable<string> Texts => Uses.Select(u => u.Text).Prepend(Text).Prepend(Question);

    /// <summary>
    /// The dream as someone with this graph sees it. A concept with an age limit the child has not reached is not in the
    /// graph, and then neither is what it is used for.
    /// </summary>
    public Dream In(ConceptGraph graph) => this with
    {
        Parts = Parts
            .Select(p => p with { Uses = p.Uses.Where(u => graph.Contains(u.ConceptId)).ToList() })
            .Where(p => p.Uses.Count > 0)
            .ToList(),
    };

    /// <summary>
    /// What the job uses the concept for. When the job only uses something that stands on it, the nearest of those is
    /// the answer, so a foundation far below has a reason too. Null when it has nothing to do with the job.
    /// </summary>
    public DreamUse? UseOf(string concept, ConceptGraph graph)
    {
        Dictionary<string, DreamUse> uses = Uses.DistinctBy(u => u.ConceptId).ToDictionary(u => u.ConceptId);
        HashSet<string> seen = [concept];
        Queue<string> next = new(seen);
        while (next.TryDequeue(out string? candidate))
        {
            if (uses.TryGetValue(candidate, out DreamUse? use))
            {
                return use;
            }

            foreach (string above in graph.Carries(candidate).Order(StringComparer.Ordinal).Where(seen.Add))
            {
                next.Enqueue(above);
            }
        }

        return null;
    }
}
