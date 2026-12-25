using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Fundament.Domain.Rdf;

namespace Fundament.Domain.Content;

/// <summary>What the overviews show of a module: enough for its card, without reading the module itself.</summary>
/// <param name="Figure">The figure of its first step, or null when that step has none.</param>
public sealed record ModuleSummary(string ConceptId, string Question, string? Figure)
{
    public static ModuleSummary Of(Module module) => new(module.ConceptId, module.Question, module.Steps[0].Figure);
}

/// <summary>A module in the index. It is found by the hashes of its files, so it is never used for another version of the module.</summary>
/// <param name="Files">The file it is in, and then the others it takes something from, such as a card that several modules sort.</param>
/// <param name="Recordings">The names of the recordings its texts would have, whether they are made or not. The first is its question.</param>
public sealed record IndexedModule(IReadOnlyList<string> Files, ModuleSummary Summary, IReadOnlyList<string> Recordings);

/// <summary>
/// The modules in short. The build reads every module once and publishes this, so a device does not have to: reading
/// Turtle is most of the work of opening the app, and it grows with every module.
/// </summary>
public sealed partial record ContentIndex(IReadOnlyList<IndexedModule> Modules)
{
    public const string FileName = "index.json";

    public static ContentIndex Empty { get; } = new([]);

    /// <param name="files">Every file with modules, as text.</param>
    public static ContentIndex Build(IReadOnlyCollection<string> files)
    {
        Dictionary<string, string> fileOf = [];
        foreach (string text in files)
        {
            string hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
            foreach (string id in RdfGraph.Parse(text, validateIris: false).Ids)
            {
                fileOf[id] = hash;
            }
        }

        RdfGraph graph = RdfGraph.Parse(string.Join('\n', files), validateIris: false);
        return new(
        [
            .. graph.SubjectsOfType("Module").Select(term =>
            {
                Module module = ContentPackage.ReadModule(graph, term);
                return new IndexedModule(
                    [.. graph.IdsFrom(term).Where(fileOf.ContainsKey).Select(id => fileOf[id]).Distinct()],
                    ModuleSummary.Of(module),
                    [.. ContentPackage.TextsOf(module).Select(Speech.NameOf).Distinct()]);
            }),
        ]);
    }

    public static ContentIndex Parse(string json) => JsonSerializer.Deserialize(json, IndexContext.Default.ContentIndex) ?? Empty;

    public string ToJson() => JsonSerializer.Serialize(this, IndexContext.Default.ContentIndex);

    [JsonSourceGenerationOptions(
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true)]
    [JsonSerializable(typeof(ContentIndex))]
    internal sealed partial class IndexContext : JsonSerializerContext;
}
