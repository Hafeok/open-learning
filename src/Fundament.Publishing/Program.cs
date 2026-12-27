// Run by the build of the app on the folder with the published content. Writes the index of the modules, and then the
// manifest: every file with its hash. Neither is in the repository, so two modules never have to edit the same list.
// With "pack" before the folder, it instead puts the recordings of a finished site together. See SpeechPacks.
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Fundament.Domain.Content;
using Fundament.Publishing;

const string Manifest = "manifest.json";
if (args is ["pack", string folder])
{
    SpeechPacks.Pack(Path.GetFullPath(folder));
    return;
}

string root = Path.GetFullPath(args.Single());

File.WriteAllText(
    Path.Combine(root, ContentIndex.FileName),
    ContentIndex.Build([.. Directory.GetFiles(Path.Combine(root, "modules")).Order(StringComparer.Ordinal).Select(File.ReadAllText)]).ToJson());

string files = string.Join(",\n", Directory.GetFiles(root, "*", SearchOption.AllDirectories)
    .Select(file => (File: file, Path: Path.GetRelativePath(root, file).Replace('\\', '/')))
    .Where(f => f.Path != Manifest)
    .OrderBy(f => f.Path, StringComparer.Ordinal)
    .Select(f => $$"""    { "path": {{JsonSerializer.Serialize(f.Path)}}, "sha256": "{{HashOf(File.ReadAllBytes(f.File))}}", "size": {{new FileInfo(f.File).Length}} }"""));
string version = HashOf(Encoding.UTF8.GetBytes(files))[..8];
File.WriteAllText(
    Path.Combine(root, Manifest),
    $"{{\n  \"version\": \"{version}\",\n  \"schema\": {ContentLibrary.SupportedSchema},\n  \"files\": [\n{files}\n  ]\n}}\n");

static string HashOf(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
