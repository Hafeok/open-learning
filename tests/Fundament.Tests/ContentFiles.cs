using Fundament.Domain.Content;

namespace Fundament.Tests;

/// <summary>The content files as the app gets them: every file in the content folders except the shapes.</summary>
internal static class ContentFiles
{
    public static string Root { get; } = Path.Combine(AppContext.BaseDirectory, "content");

    public static IReadOnlyList<string> Paths { get; } = ReadPaths();

    public static IReadOnlyList<string> Turtle { get; } =
        Paths.Where(p => p.EndsWith(".ttl", StringComparison.Ordinal)).Select(Read).ToList();

    public static ContentPackage Package { get; } = ContentPackage.Read(Turtle);

    public static string Read(string path) => File.ReadAllText(Path.Combine(Root, path));

    private static List<string> ReadPaths() =>
        Directory.EnumerateFiles(Root, "*", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(Root, file).Replace('\\', '/'))
            .Where(path => !path.StartsWith("shapes/", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .ToList();
}
