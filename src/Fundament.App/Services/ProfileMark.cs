namespace Fundament.App.Services;

/// <summary>What a child sees on their own door: an animal from the tree and one of the three shapes.</summary>
public sealed record ProfileMark(string? Animal, string? Shape)
{
    public static readonly IReadOnlyList<string> Shapes = ["math", "language", "physics"];

    /// <summary>Animals a child knows at a glance. Each has a drawing in the tree of the animals.</summary>
    public static IReadOnlyDictionary<string, string> AnimalNames => Fundament.Domain.Content.ButtonNames.Animals;

    public static IEnumerable<string> Animals => AnimalNames.Keys;

    public static ProfileMark Parse(string? text) => text?.Split(';') is [var animal, var shape]
        ? new(Animals.Contains(animal) ? animal : null, Shapes.Contains(shape) ? shape : null)
        : new(null, null);

    public override string ToString() => $"{Animal};{Shape}";
}
