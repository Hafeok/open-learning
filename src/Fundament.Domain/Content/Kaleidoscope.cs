namespace Fundament.Domain.Content;

/// <summary>
/// Two mirrors that meet. With one of these angles between them, the last two reflections fall on top of each other,
/// so the pictures go all the way round without a crack.
/// </summary>
public static class Kaleidoscope
{
    /// <summary>The angles to choose from, widest first. At 180 degrees the two are one flat mirror.</summary>
    public static readonly IReadOnlyList<int> Angles = [180, 90, 60, 45, 36, 30, 20, 15];

    /// <summary>How many pictures there are of the same piece. The piece itself is one of them.</summary>
    public static int Pictures(int degrees) => 360 / degrees;

    /// <summary>How many ways the whole pattern can be folded in half.</summary>
    public static int Axes(int degrees) => 180 / degrees;
}
