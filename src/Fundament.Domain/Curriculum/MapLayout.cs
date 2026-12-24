namespace Fundament.Domain.Curriculum;

/// <summary>A concept on the map. X is in percent of the width; row 0 is at the bottom.</summary>
public sealed record MapNode(Concept Concept, double X, int Row);

public sealed record MapEdge(MapNode From, MapNode To);

/// <summary>
/// Places a slice of the graph: subjects are columns, and what carries lies below what it carries.
/// </summary>
public sealed class MapLayout
{
    public MapLayout(ConceptGraph graph, IReadOnlyCollection<string> slice)
    {
        // An edge stands for "stands on, with nothing on the map in between", so the map stays connected
        // when the slice leaves out a concept on the way.
        Dictionary<string, List<string>> below = slice.ToDictionary(
            c => c,
            c =>
            {
                List<string> foundation = slice.Where(graph.Foundation(c).Contains).ToList();
                return foundation.Where(b => !foundation.Any(m => graph.Foundation(m).Contains(b))).ToList();
            });

        Dictionary<string, int> rows = [];
        foreach (string concept in slice.OrderBy(graph.Depth))
        {
            rows[concept] = below[concept].Count == 0 ? 0 : below[concept].Max(b => rows[b]) + 1;
        }

        List<IGrouping<Subject, string>> subjects = slice
            .GroupBy(c => graph[c].Subject)
            .OrderBy(g => g.Key.Order)
            .ThenBy(g => g.Key.Id, StringComparer.Ordinal)
            .ToList();
        List<int> widths = subjects.Select(s => s.GroupBy(c => rows[c]).Max(row => row.Count())).ToList();
        Columns = widths.Sum();
        Rows = rows.Count == 0 ? 0 : rows.Values.Max() + 1;

        Dictionary<string, MapNode> nodes = [];
        int offset = 0;
        foreach ((IGrouping<Subject, string> subject, int width) in subjects.Zip(widths))
        {
            foreach (IGrouping<int, string> row in subject.GroupBy(c => rows[c]))
            {
                // What carries the most of the slice stands in the first column, above its own foundation.
                IEnumerable<string> ordered = row
                    .OrderByDescending(c => slice.Count(o => graph.Foundation(o).Contains(c)))
                    .ThenBy(c => c, StringComparer.Ordinal);
                foreach ((int index, string concept) in ordered.Index())
                {
                    nodes[concept] = new MapNode(graph[concept], (offset + index + 0.5) / Columns * 100, row.Key);
                }
            }

            offset += width;
        }

        Nodes = nodes.Values.OrderBy(n => n.Row).ThenBy(n => n.X).ToList();
        Edges = below.SelectMany(e => e.Value.Select(b => new MapEdge(nodes[b], nodes[e.Key]))).ToList();
    }

    public IReadOnlyList<MapNode> Nodes { get; }

    public IReadOnlyList<MapEdge> Edges { get; }

    public int Rows { get; }

    public int Columns { get; }
}
