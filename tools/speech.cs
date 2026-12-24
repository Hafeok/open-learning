#!/usr/bin/env dotnet
#:project ../src/Fundament.Domain/Fundament.Domain.csproj
#:property PublishAot=false

// Lists the texts that have no recording, one per line: the file to make, a tab, and the text.
//   dotnet run tools/speech.cs               the texts in the modules and the dreams
//   dotnet run tools/speech.cs -- --goals    also the goals of the concepts
//   dotnet run tools/speech.cs -- --animals  also the chosen animals and branches in the tree
//   dotnet run tools/speech.cs -- --elements also the substances in the periodic table
//   dotnet run tools/speech.cs -- --buttons  also the names of the buttons
//   dotnet run tools/speech.cs -- --prune    also deletes recordings of texts that are gone or changed
using Fundament.Domain.Content;
using Fundament.Domain.Elements;
using Fundament.Domain.Tree;

string[] sources = [.. Directory.GetFiles("curriculum", "*.ttl"), "matematik.ttl", .. Directory.GetFiles("content/modules", "*.ttl"),
    .. Directory.Exists("content/dreams") ? Directory.GetFiles("content/dreams", "*.ttl") : []];
ContentPackage package = ContentPackage.Read(sources.Select(File.ReadAllText));

string[] animals = File.Exists("content/tree/animals.tree")
    ? AnimalTree.Read(new Dictionary<string, string> { ["tree/animals.tree"] = File.ReadAllText("content/tree/animals.tree") })!
        .Chosen.SelectMany(AnimalText.Spoken).Distinct().ToArray()
    : [];

string[] elements = File.Exists("content/elements/elements.table")
    ? SubstanceTable.Read(new Dictionary<string, string> { ["elements/elements.table"] = File.ReadAllText("content/elements/elements.table") })!
        .Substances.Select(SubstanceText.About).ToArray()
    : [];

if (args.Contains("--prune") && Directory.Exists("content/speech"))
{
    HashSet<string> used = package.SpokenTexts.Concat(animals).Concat(elements).Select(t => Path.GetFileName(Speech.PathOf(t))).ToHashSet();
    foreach (string stale in Directory.GetFiles("content/speech", "*.mp3").Where(f => !used.Contains(Path.GetFileName(f))))
    {
        File.Delete(stale);
        Console.Error.WriteLine($"Deleted {stale}");
    }
}

IEnumerable<string> texts = args.Contains("--goals") ? package.SpokenTexts : package.ModuleTexts.Concat(package.DreamTexts);
texts = args.Contains("--animals") ? texts.Concat(animals) : texts;
texts = args.Contains("--buttons") ? texts.Concat(package.ButtonTexts) : texts;
foreach (string text in args.Contains("--elements") ? texts.Concat(elements) : texts)
{
    string file = $"content/{Speech.PathOf(text)}";
    if (!File.Exists(file))
    {
        Console.WriteLine($"{file}\t{text}");
    }
}
