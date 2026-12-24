namespace Fundament.Domain.Elements;

/// <summary>
/// How far up the thermometer a temperature is. The cold and the everyday part get more room than their degrees,
/// because so many substances change there.
/// </summary>
public static class TemperatureScale
{
    public const int Coldest = -273;
    public const int Warmest = 6000;
    public const int Length = 1000;

    private static readonly (int Position, int Temperature)[] Marks =
        [(0, Coldest), (300, 0), (450, 100), (700, 1500), (Length, Warmest)];

    public static double PositionOf(int temperature) =>
        Between(Math.Clamp(temperature, Coldest, Warmest), m => m.Temperature, m => m.Position);

    public static int TemperatureAt(int position) =>
        (int)Math.Round(Between(Math.Clamp(position, 0, Length), m => m.Position, m => m.Temperature));

    private static double Between(int at, Func<(int Position, int Temperature), int> from, Func<(int Position, int Temperature), int> to)
    {
        int end = Math.Max(1, Array.FindIndex(Marks, m => from(m) >= at));
        (int Position, int Temperature) low = Marks[end - 1], high = Marks[end];
        return to(low) + ((double)(at - from(low)) / (from(high) - from(low)) * (to(high) - to(low)));
    }
}
