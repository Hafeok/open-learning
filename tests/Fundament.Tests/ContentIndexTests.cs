using Fundament.Domain.Content;

namespace Fundament.Tests;

public class ContentIndexTests
{
    private static readonly string[] Files =
        ContentFiles.Paths.Where(p => p.StartsWith("modules/", StringComparison.Ordinal)).Select(ContentFiles.Read).ToArray();

    private static readonly ContentIndex Index = ContentIndex.Build(Files);

    /// <summary>A module takes cards and more from other files. Without them it could not be opened.</summary>
    [Fact]
    public void Every_module_can_be_read_from_the_files_in_the_index_alone()
    {
        Dictionary<string, string> byHash = Files.ToDictionary(
            f => Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(f))));
        ContentPackage package = ContentPackage.Read(
            ContentFiles.Paths.Where(p => p.StartsWith("curriculum/", StringComparison.Ordinal)).Select(ContentFiles.Read),
            Index.Modules.Select(m => (m, m.Files.Select(f => byHash[f]))));

        Assert.Equal(ContentFiles.Package.Summaries.OrderBy(s => s.ConceptId), package.Summaries.OrderBy(s => s.ConceptId));
        Assert.Equal(ContentFiles.Package.ModuleTexts.Order(), package.ModuleTexts.Order());
        Assert.Equal(ContentFiles.Package.Recordings.Order(), package.Recordings.Order());
    }

    [Fact]
    public void The_index_survives_being_written() => Assert.Equal(Index.ToJson(), ContentIndex.Parse(Index.ToJson()).ToJson());
}
