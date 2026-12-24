using Fundament.Domain.Curriculum;

namespace Fundament.Domain.Learning;

/// <summary>
/// Chooses the few concepts to put on the map at one time. The whole graph has hundreds, and a map of
/// them all explains nothing.
/// </summary>
public static class MapSlice
{
    public const int MaxConcepts = 15;

    /// <summary>
    /// The goal, the way to it from the bottom up, and what it already stands on. When the way is too long
    /// for one map, the part furthest from the child is left out.
    /// </summary>
    public static IReadOnlyList<string> TowardsGoal(ConceptGraph graph, Progress progress, string goal) =>
        new[] { goal }
            .Concat(progress.PathTo(goal))
            .Concat(graph.Foundation(goal).OrderByDescending(graph.Depth).ThenBy(c => c, StringComparer.Ordinal))
            .Distinct()
            .Take(MaxConcepts)
            .ToList();
}
