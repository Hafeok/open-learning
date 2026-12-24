namespace Fundament.Domain.Curriculum;

/// <summary>A module in the skill tree. X counts modules from the left, and tier 0 is where everything begins.</summary>
public sealed record SkillNode(Concept Concept, double X, int Tier);

/// <summary>A line from what carries to what it opens. It has a point in every tier it passes, so it goes around the modules there.</summary>
public sealed record SkillEdge(SkillNode From, SkillNode To, IReadOnlyList<(double X, int Tier)> Through);

/// <summary>
/// The modules sorted topologically into tiers, like the skill tree of a game: a module lies in the tier after the
/// last one it needs. Progress has no say, so a module never moves and the child can remember where it is.
/// </summary>
public sealed class SkillTree
{
    private const int Sweeps = 24;

    // A line needs less room than a module.
    private const double LineWidth = 0.3;

    private sealed class Place(string? concept, int tier)
    {
        /// <summary>Null where a line passes through the tier.</summary>
        public string? Concept { get; } = concept;

        public int Tier { get; } = tier;

        public List<Place> Up { get; } = [];

        public List<Place> Down { get; } = [];

        public double X { get; set; }

        public double Width => Concept is null ? LineWidth : 1;
    }

    public SkillTree(ConceptGraph graph, Func<string, bool> hasModule)
    {
        // A concept is always deeper than what it stands on, so going by depth meets what is needed first.
        List<string> modules = graph.Concepts.Select(c => c.Id).Where(hasModule)
            .OrderBy(graph.Depth)
            .ThenBy(c => graph[c].Subject.Order)
            .ThenBy(c => c, StringComparer.Ordinal)
            .ToList();

        // Only what stands directly below: a line past another module on the way would say the same twice.
        Dictionary<string, List<string>> needs = modules.ToDictionary(c => c, c =>
        {
            List<string> foundation = modules.Where(graph.Foundation(c).Contains).ToList();
            return foundation.Where(b => !foundation.Any(m => graph.Foundation(m).Contains(b))).ToList();
        });

        Dictionary<string, Place> places = [];
        List<List<Place>> tiers = [];
        List<(string From, string To, List<Place> Through)> lines = [];
        foreach (string concept in modules)
        {
            Place place = Add(new Place(concept, needs[concept].Select(n => places[n].Tier + 1).DefaultIfEmpty(0).Max()));
            places[concept] = place;
            foreach (string need in needs[concept])
            {
                List<Place> through = [];
                Place last = places[need];
                for (int tier = last.Tier + 1; tier < place.Tier; tier++)
                {
                    through.Add(Add(new Place(null, tier)));
                    Join(last, through[^1]);
                    last = through[^1];
                }

                Join(last, place);
                lines.Add((need, concept, through));
            }
        }

        Untangle(tiers);
        Spread(tiers);

        Tiers = tiers.Count;
        Width = tiers.Count == 0 ? 0 : tiers.Max(t => t[^1].X + (t[^1].Width / 2));
        Dictionary<string, SkillNode> nodes = places.ToDictionary(p => p.Key, p => new SkillNode(graph[p.Key], p.Value.X, p.Value.Tier));
        Nodes = nodes.Values.OrderBy(n => n.Tier).ThenBy(n => n.X).ToList();
        Edges = lines.Select(l => new SkillEdge(nodes[l.From], nodes[l.To], l.Through.Select(p => (p.X, p.Tier)).ToList())).ToList();

        Place Add(Place place)
        {
            while (tiers.Count <= place.Tier)
            {
                tiers.Add([]);
            }

            tiers[place.Tier].Add(place);
            return place;
        }

        static void Join(Place up, Place down)
        {
            up.Down.Add(down);
            down.Up.Add(up);
        }
    }

    /// <summary>Topological: never a module before one that it needs.</summary>
    public IReadOnlyList<SkillNode> Nodes { get; }

    public IReadOnlyList<SkillEdge> Edges { get; }

    public int Tiers { get; }

    /// <summary>In modules side by side.</summary>
    public double Width { get; }

    /// <summary>Puts each place near the middle of its neighbours, tier by tier, and keeps the order with the fewest crossings.</summary>
    private static void Untangle(List<List<Place>> tiers)
    {
        List<List<Place>> best = Copy();
        int fewest = Crossings(tiers);
        for (int sweep = 0; sweep < Sweeps && fewest > 0; sweep++)
        {
            bool isDown = sweep % 2 == 0;
            foreach (List<Place> tier in isDown ? tiers : Enumerable.Reverse(tiers))
            {
                Dictionary<Place, double> middle = [];
                foreach ((int index, Place place) in tier.Index())
                {
                    List<Place> near = isDown ? place.Up : place.Down;
                    middle[place] = near.Count == 0 ? index : near.Average(n => (double)tiers[n.Tier].IndexOf(n));
                }

                List<Place> sorted = [.. tier.OrderBy(p => middle[p])];
                tier.Clear();
                tier.AddRange(sorted);
            }

            int crossings = Crossings(tiers);
            if (crossings < fewest)
            {
                (fewest, best) = (crossings, Copy());
            }
        }

        for (int i = 0; i < tiers.Count; i++)
        {
            tiers[i] = best[i];
        }

        List<List<Place>> Copy() => tiers.ConvertAll(t => t.ToList());
    }

    private static int Crossings(List<List<Place>> tiers)
    {
        int count = 0;
        for (int tier = 0; tier + 1 < tiers.Count; tier++)
        {
            Dictionary<Place, int> below = tiers[tier + 1].Index().ToDictionary(p => p.Item, p => p.Index);
            List<int> ends = tiers[tier].SelectMany(p => p.Down.Select(d => below[d]).Order()).ToList();
            count += ends.Index().Sum(e => ends.Take(e.Index).Count(before => before > e.Item));
        }

        return count;
    }

    /// <summary>Moves each place towards its neighbours without changing the order, so the lines are short and straight.</summary>
    private static void Spread(List<List<Place>> tiers)
    {
        foreach (List<Place> tier in tiers)
        {
            Settle(tier, _ => 0);
        }

        for (int sweep = 0; sweep < Sweeps; sweep++)
        {
            foreach (List<Place> tier in sweep % 2 == 0 ? tiers : Enumerable.Reverse(tiers))
            {
                Settle(tier, p => p.Up.Concat(p.Down).Select(n => n.X).DefaultIfEmpty(p.X).Average());
            }
        }

        double left = tiers.Count == 0 ? 0 : tiers.Min(t => t[0].X - (t[0].Width / 2));
        foreach (Place place in tiers.SelectMany(t => t))
        {
            place.X -= left;
        }
    }

    // As close to where each one wants to be as the room allows. Those that want the same spot share it around its middle.
    private static void Settle(List<Place> tier, Func<Place, double> wanted)
    {
        double offset = 0;
        double[] offsets = new double[tier.Count];
        Stack<(double Sum, int Count)> groups = [];
        for (int i = 0; i < tier.Count; i++)
        {
            offset += i == 0 ? 0 : (tier[i - 1].Width + tier[i].Width) / 2;
            offsets[i] = offset;
            (double Sum, int Count) group = (wanted(tier[i]) - offset, 1);
            while (groups.TryPeek(out var before) && before.Sum / before.Count > group.Sum / group.Count)
            {
                groups.Pop();
                group = (before.Sum + group.Sum, before.Count + group.Count);
            }

            groups.Push(group);
        }

        int next = 0;
        foreach ((double sum, int count) in groups.Reverse())
        {
            for (int i = 0; i < count; i++, next++)
            {
                tier[next].X = (sum / count) + offsets[next];
            }
        }
    }
}
