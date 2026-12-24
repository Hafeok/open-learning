namespace Fundament.Domain.Elements;

public enum Phase
{
    Solid,
    Liquid,
    Gas,

    /// <summary>Nobody has a reliable measurement at this temperature.</summary>
    Unknown,
}

/// <summary>
/// An element, or one of the few other substances. The temperatures are whole degrees celsius at normal air pressure.
/// </summary>
/// <param name="Number">The atomic number, or null when it is not an element.</param>
/// <param name="Danish">The everyday name.</param>
/// <param name="Term">The name in chemistry, or null when it is the same.</param>
public sealed record Substance(int? Number, string Symbol, string Danish, string? Term)
{
    /// <summary>Where it melts, or where it turns straight into gas when it is never liquid. Null when it is not known.</summary>
    public int? Melts { get; init; }

    public int? Boils { get; init; }

    /// <summary>Whether <see cref="Melts"/> is calculated, not measured.</summary>
    public bool IsCalculated { get; init; }

    /// <summary>It stays liquid however cold it gets.</summary>
    public bool IsNeverSolid { get; init; }

    /// <summary>It turns from solid straight into gas.</summary>
    public bool IsNeverLiquid { get; init; }

    /// <summary>The temperatures where it changes phase, the coldest first.</summary>
    public IEnumerable<int> Changes => new[] { Melts, Boils }.OfType<int>();

    public Phase PhaseAt(int temperature)
    {
        if (temperature >= Boils || (IsNeverLiquid && temperature >= Melts))
        {
            return Phase.Gas;
        }

        if (temperature < Melts)
        {
            return Phase.Solid;
        }

        return Boils is null ? Phase.Unknown : Phase.Liquid;
    }
}

/// <summary>A temperature people know, to compare with.</summary>
public sealed record Landmark(int Temperature, string Label);
