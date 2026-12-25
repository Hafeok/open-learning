namespace Fundament.Tests;

/// <summary>The source itself, for the rules about code that only show in the text of it.</summary>
public static class Repository
{
    public static string Root { get; } = FindRoot();

    /// <summary>The components of a project, without what the build makes.</summary>
    public static IEnumerable<string> Components(string project) => Directory
        .EnumerateFiles(Path.Combine(Root, "src", project), "*.razor", SearchOption.AllDirectories)
        .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
            && Path.GetFileName(f) != "_Imports.razor");

    private static string FindRoot()
    {
        string root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "Fundament.slnx")))
        {
            root = Path.GetDirectoryName(root)!;
        }

        return root;
    }
}
