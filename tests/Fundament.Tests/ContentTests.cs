using System.Text;
using System.Text.RegularExpressions;
using Fundament.Domain.Content;
using Fundament.Domain.Elements;
using Fundament.Domain.Rdf;
using Fundament.Domain.Tree;
using Varve.Rdf;
using Varve.Shacl;
using Varve.Shacl.Model;
using Varve.Shacl.Sparql;

namespace Fundament.Tests;

/// <summary>The gate for content: shapes, answers and references. Runs over whatever is in content/.</summary>
public class ContentTests
{
    private static readonly string[] TaskTypes =
    [
        "TryTask", "BuildWordTask", "SplitWordTask", "NumberTask", "GridTask", "LineTask", "PointTask", "OrderTask", "GearTask", "MirrorTask",
        "SortTask", "MatchWordsTask", "FillSentencesTask", "MarkWordsTask", "PunctuateTask", "EvidenceTask", "CalculationTemplate",
    ];

    private static readonly string[] DescribedTypes = [.. TaskTypes, "Concept", "Module", "Card", "Passage", "Dream"];

    /// <summary>Enough to show that a rule catches a mistake, and much faster to check than everything.</summary>
    private static readonly string Mathematics = ContentFiles.Read("curriculum/matematik.ttl");

    private static readonly RdfGraph ContentGraph = RdfGraph.Parse(string.Join('\n', ContentFiles.Turtle));

    [Fact]
    public void Content_conforms_to_the_shapes() => Assert.Empty(Violations(string.Join('\n', ContentFiles.Turtle)));

    [Fact]
    public void A_cycle_is_refused() =>
        Assert.Contains(
            Violations(Mathematics + "\nf:plus f:requires f:gange ."),
            m => m.Contains("kræver sig selv"));

    [Fact]
    public void A_requirement_on_a_higher_stage_is_refused() =>
        Assert.Contains(
            Violations(Mathematics + "\nf:plus f:requires f:forhold ."),
            m => m.Contains("højere trin"));

    [Theory]
    [InlineData("f:minAgee 12", "minAgee")]
    [InlineData("f:goal \"Lær at regne\"@da", "Jeg kan")]
    [InlineData("f:gradeBand 7", "gradeBand")]
    public void A_concept_with_a_mistake_in_a_field_is_refused(string field, string expected) =>
        Assert.Contains(
            Violations($"@prefix f: <https://example.org/fundament#> . f:test a f:Concept ; {field} ."),
            m => m.Contains(expected));

    [Fact]
    public void A_task_or_a_step_with_an_unknown_field_is_refused()
    {
        List<string> violations = Violations("""
            @prefix f: <https://example.org/fundament#> .
            f:test-opgave a f:NumberTask ; f:figur "gears-two" .
            f:modul-test a f:Module ; f:steps ( [ f:text "To hjul."@da ; f:figur "gears-two" ] ) .
            """);
        Assert.Contains(violations, m => m.StartsWith("https://example.org/fundament#test-opgave") && m.Contains("figur"));
        Assert.Contains(violations, m => m.Contains("Et trin har kun"));
    }

    [Fact]
    public void Everything_is_described_in_one_file_only() =>
        Assert.Empty(ContentFiles.Turtle.Select(file => RdfGraph.Parse(file))
            .SelectMany(file => DescribedTypes.SelectMany(file.SubjectsOfType).Select(s => s.Value()).Distinct())
            .GroupBy(id => id)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key));

    [Fact]
    public void An_id_can_stand_in_an_address() =>
        Assert.All(
            DescribedTypes.SelectMany(ContentGraph.SubjectsOfType).Select(s => s.LocalName()!),
            id => Assert.Matches("^[a-z0-9]+(-[a-z0-9]+)*$", id));

    [Fact]
    public void Every_module_says_how_its_answers_were_checked() =>
        Assert.All(
            ContentFiles.Paths.Where(p => p.StartsWith("modules/", StringComparison.Ordinal)),
            path => Assert.Contains("Kontrol af facit", ContentFiles.Read(path)));

    /// <summary>
    /// An address in a comment is seen by nobody who learns. The modules in the list are from before the rule.
    /// Give one its sources, and delete its line in the same pull request.
    /// </summary>
    [Fact]
    public void Every_module_shows_its_sources_or_says_why_it_has_none()
    {
        HashSet<string> waiting = [.. File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "modules-without-sources.txt"))];
        Assert.All(
            ContentFiles.Paths.Where(p => p.StartsWith("modules/", StringComparison.Ordinal) && !waiting.Contains(Path.GetFileNameWithoutExtension(p))),
            path =>
            {
                string file = ContentFiles.Read(path);
                Assert.DoesNotMatch("(?m)^ *#.*https?://", file);
                Assert.Matches(@"f:sources? |# Ingen kilder:", file);
            });
    }

    [Theory]
    [InlineData("f:modul-test a f:Module ;", ".")]
    [InlineData("f:test a f:NumberTask ;", ".")]
    [InlineData("f:modul-test a f:Module ; f:steps ( [ f:text \"Vand.\"@da ;", "] ) .")]
    public void A_source_says_what_it_backs_and_where_to_read_it(string place, string end)
    {
        const string good = "f:claim \"Vand koger.\"@da ; f:title \"Vand\" ; f:url <https://lex.dk/vand>";
        Assert.False(IsRefused(good));
        Assert.False(IsRefused(good + " ; f:read \"2026-12-25\"^^xsd:date"));
        Assert.True(IsRefused(good + " ; f:read \"i går\""));
        Assert.True(IsRefused(good.Replace("f:claim \"Vand koger.\"@da ;", "")));
        Assert.True(IsRefused(good.Replace("f:title \"Vand\" ;", "")));
        Assert.True(IsRefused(good.Replace("<https://lex.dk/vand>", "\"lex.dk\"")));

        bool IsRefused(string source) => Violations($"""
            @prefix f: <https://example.org/fundament#> .
            @prefix xsd: <http://www.w3.org/2001/XMLSchema#> .
            {place} f:sources ( [ {source} ] ) {end}
            """).Any(m => m.Contains("En kilde har"));
    }

    [Fact]
    public void Every_dream_says_where_its_facts_come_from() =>
        Assert.All(
            ContentFiles.Paths.Where(p => p.StartsWith("dreams/", StringComparison.Ordinal)),
            path => Assert.Matches("(?s)(# Kilder:|f:sources ).*https://", ContentFiles.Read(path)));

    [Fact]
    public void A_dream_uses_a_concept_once() =>
        Assert.All(ContentFiles.Package.Dreams, d => Assert.Equal(d.Uses.Count(), d.Uses.Select(u => u.ConceptId).Distinct().Count()));

    [Fact]
    public void A_dream_with_a_mistake_is_refused()
    {
        List<string> violations = Violations("""
            @prefix f: <https://example.org/fundament#> .
            f:droem-test a f:Dream ; f:label "Test"@da ; f:figur "x" ; f:question "Hvad er det"@da ;
              f:parts ( [ f:label "Bilen"@da ; f:uses ( [ f:concept f:findes-ikke ; f:text "Til noget."@da ] ) ] ) .
            """);
        Assert.Contains(violations, m => m.Contains("figur"));
        Assert.Contains(violations, m => m.Contains("mindst to dele"));
        Assert.Contains(violations, m => m.Contains("mindst 8 emner"));
    }

    [Fact]
    public void Every_task_belongs_to_one_module()
    {
        IEnumerable<string> listed = ContentGraph.SubjectsOfType("Module")
            .SelectMany(m => ContentGraph.List(m, "tasks").Concat(ContentGraph.List(m, "templates")))
            .Select(t => t.LocalName()!);
        IEnumerable<string> written = TaskTypes.SelectMany(ContentGraph.SubjectsOfType).Select(t => t.LocalName()!);
        Assert.Equal(written.Order(StringComparer.Ordinal), listed.Order(StringComparer.Ordinal));
    }

    /// <summary>
    /// A figure is put into the page as it is. It takes its colours from the design system, and a figure that
    /// stands alone says what it shows. The names of cards and words are written beside theirs.
    /// </summary>
    [Fact]
    public void Figures_are_safe_and_follow_the_design_system()
    {
        Assert.All(ContentFiles.Paths.Where(p => p.StartsWith("figures/", StringComparison.Ordinal)), path =>
        {
            string svg = ContentFiles.Read(path);
            Assert.DoesNotMatch(@"<(script|style|foreignObject|image|animate|filter|a)\b|\son\w+=|href=""(?!#)", svg);
            Assert.DoesNotMatch(@"(fill|stroke)=""(?!none""|var\(--|currentColor"")", svg);
        });
        Assert.All(
            ContentFiles.Package.Modules.SelectMany(m => m.Steps.Select(s => s.Figure).Concat(m.Tasks.Select(t => t.Figure)))
                .Concat(ContentFiles.Package.Dreams.Select(d => d.Figure))
                .OfType<string>().Distinct(),
            figure => Assert.Matches("^<svg [^>]*aria-label=\"[^\"]+\"", ContentFiles.Read($"figures/{figure}.svg")));
    }

    /// <summary>What a figure says about how it moves is read by live.js, which does not say so when it is wrong.</summary>
    [Fact]
    public void A_figure_that_moves_says_how() =>
        Assert.All(
            ContentFiles.Paths.Where(p => p.StartsWith("figures/", StringComparison.Ordinal))
                .Select(p => (Path: p, Svg: ContentFiles.Read(p)))
                .Where(f => Regex.IsMatch(f.Svg, @"\sdata-(live|move|turn|size|show|way|count|grip|around|phase)=")),
            f => Assert.Empty(LiveFigure.Mistakes(f.Svg)));

    [Theory]
    [InlineData("<svg data-live=\"0,4\" data-start=\"1\"><g data-turn=\"0:0 4:90\" data-around=\"5,5\" data-grip=\"5,1\" transform=\"rotate(22 5 5)\"/></svg>", "")]
    [InlineData("<svg><g data-move=\"0:0,0 4:9,0\" transform=\"\"/></svg>", "data-live")]
    [InlineData("<svg data-live=\"4,0\"><g data-show=\"0,1\" visibility=\"hidden\"/></svg>", "data-live")]
    [InlineData("<svg data-live=\"0,4\"></svg>", "nothing moves")]
    [InlineData("<svg data-live=\"0,4\"><g data-move=\"4:0,0 0:9,0\" transform=\"\"/></svg>", "data-move")]
    [InlineData("<svg data-live=\"0,4\"><g data-move=\"0:0 4:9\" transform=\"\"/></svg>", "data-move")]
    [InlineData("<svg data-live=\"0,4\"><g data-turn=\"0:0 4:9\" transform=\"\"/></svg>", "data-around")]
    [InlineData("<svg data-live=\"0,4\"><g data-show=\"0,1\" data-grip=\"1,1\" visibility=\"hidden\"/></svg>", "data-grip")]
    [InlineData("<svg data-live=\"0,4\"><g data-move=\"0:0,0 4:9,0\"/></svg>", "at the start")]
    public void A_mistake_in_a_figure_that_moves_is_found(string svg, string mistake)
    {
        if (mistake.Length == 0)
        {
            Assert.Empty(LiveFigure.Mistakes(svg));
        }
        else
        {
            Assert.Contains(LiveFigure.Mistakes(svg), m => m.Contains(mistake));
        }
    }

    /// <summary>
    /// Explanation and tasks take turns. The modules in the list are from before the rule. Give one its tasks along
    /// the way, and delete its line in the same pull request.
    /// </summary>
    [Fact]
    public void Explanation_and_tasks_take_turns()
    {
        string[] waiting = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "modules-without-turns.txt"));
        Assert.Equal(
            waiting.Order(StringComparer.Ordinal),
            ContentFiles.Package.Modules.Where(m => LongestWait(m) is null).Select(m => m.ConceptId).Order(StringComparer.Ordinal));
        Assert.All(ContentFiles.Package.Modules.Where(m => LongestWait(m) is not null), m =>
        {
            Assert.InRange(m.Steps.Index().First(s => s.Item.Then.Count > 0).Index, 0, 2);
            Assert.InRange(LongestWait(m)!.Value, 1, 4);
            string[] placed = [.. m.Steps.SelectMany(s => s.Then)];
            Assert.Equal(placed.Distinct(), placed);
            Assert.All(placed, id => Assert.NotNull(m.FindTask(id)));
        });
    }

    /// <summary>The most steps in a row without a task, or null when all tasks come after the explanation.</summary>
    private static int? LongestWait(Module module)
    {
        int waited = 0;
        int longest = 0;
        foreach (ExplanationStep step in module.Steps)
        {
            longest = Math.Max(longest, ++waited);
            waited = step.Then.Count > 0 ? 0 : waited;
        }

        return module.Steps.Any(s => s.Then.Count > 0) ? longest : null;
    }

    /// <summary>In most figures a colour means a part. Only a figure about colour itself, named so, may use the plain colours.</summary>
    [Fact]
    public void Only_figures_about_colour_use_the_plain_colours() =>
        Assert.All(
            ContentFiles.Paths.Where(p => p.StartsWith("figures/", StringComparison.Ordinal)),
            path => Assert.True(path.StartsWith("figures/colour-", StringComparison.Ordinal) || !ContentFiles.Read(path).Contains("var(--hue-"), path));

    /// <summary>The specification is what a module is written from, so it must name every kind and field the shapes know.</summary>
    [Fact]
    public void The_specification_names_every_field_the_shapes_know()
    {
        string specification = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "11-indholdsspecifikation.md"));
        IEnumerable<string> known = Regex.Matches(
                ContentFiles.Read("shapes/fundament-shapes.ttl"),
                @"sh:targetClass f:(\w+) ;\s+sh:closed true ;\s+sh:ignoredProperties \( ([^)]*) \)")
            .SelectMany(m => m.Groups[2].Value.Split(' ').Where(f => f.StartsWith("f:", StringComparison.Ordinal))
                .Select(f => f[2..]).Append(m.Groups[1].Value))
            .Distinct();
        Assert.NotEmpty(known);
        Assert.All(known, name => Assert.Matches($"`(f:)?{name}`", specification));
    }

    [Fact]
    public void Each_file_parses_on_its_own() =>
        Assert.All(ContentFiles.Turtle, file => RdfGraph.Parse(file));

    [Fact]
    public void Every_module_teaches_a_concept_that_exists() =>
        Assert.All(ContentFiles.Package.Modules, m => Assert.True(ContentFiles.Package.Graph.Contains(m.ConceptId)));

    [Fact]
    public void Every_figure_is_in_the_package() =>
        Assert.All(
            ContentFiles.Package.Modules.SelectMany(m => m.Steps).Select(s => s.Figure)
                .Concat(ContentFiles.Package.Modules.SelectMany(m => m.Tasks).Select(t => t.Figure))
                .Concat(MatchTasks.SelectMany(t => t.Pictures).Select(p => p.Figure))
                .Concat(SortTasks.SelectMany(t => t.Cards).Select(c => c.Figure))
                .Concat(ContentFiles.Package.Dreams.Select(d => d.Figure))
                .OfType<string>(),
            figure => Assert.Contains($"figures/{figure}.svg", ContentFiles.Paths));

    [Fact]
    public void Parts_give_the_word() =>
        Assert.All(WordTasks, t => Assert.Equal(t.Word, string.Concat(t.Parts)));

    [Fact]
    public void Tiles_are_distinct_so_two_equal_tiles_cannot_be_confused() =>
        Assert.All(WordTasks.OfType<BuildWordTask>(), t => Assert.Equal(t.Tiles.Count, t.Tiles.Distinct().Count()));

    [Fact]
    public void A_word_is_split_in_exactly_two() =>
        Assert.All(WordTasks.OfType<SplitWordTask>(), t => Assert.Equal(2, t.Parts.Count));

    [Fact]
    public void A_grid_task_can_be_solved_on_the_board() =>
        Assert.All(ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<GridTask>(), t => Assert.True(t.IsPossible));

    [Fact]
    public void A_number_line_has_a_tick_for_the_answer_and_does_not_show_it() =>
        Assert.All(ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<LineTask>(), t => Assert.True(t.IsPossible, t.Id));

    [Fact]
    public void A_point_has_a_crossing_and_is_not_drawn_there_already() =>
        Assert.All(ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<PointTask>(), t => Assert.True(t.IsPossible, t.Id));

    [Fact]
    public void Tiles_to_order_are_distinct_and_do_not_lie_in_order_already() =>
        Assert.All(ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<OrderTask>(), t =>
        {
            Assert.Equal(t.Order.Count, t.Order.Distinct().Count());
            Assert.NotEqual(t.Order, t.Tiles);
            Assert.NotEqual(t.Order.Reverse(), t.Tiles);
        });

    [Fact]
    public void A_mirror_fits_on_the_screen_and_the_figure_cannot_just_be_copied()
    {
        Assert.All(MirrorTasks.Select(t => t.Board).Concat(ContentFiles.Package.Modules.SelectMany(m => m.Steps).Select(s => s.Mirror).OfType<MirrorBoard>()), b =>
        {
            Assert.All(b.Figure, row => Assert.Equal(b.Columns, row.Length));
            Assert.InRange(b.IsUpright ? b.Columns : b.Rows, 1, MirrorBoard.MaxDepth);
            Assert.InRange(b.IsUpright ? b.Rows : b.Columns, 1, MirrorBoard.MaxLength);
        });
        Assert.All(MirrorTasks, t => Assert.NotEqual(MirrorBoard.Format(t.Board.FigureCells), MirrorBoard.Format(t.Board.ImageCells)));
    }

    [Fact]
    public void A_row_of_gears_is_too_long_to_guess() =>
        Assert.All(ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<GearTask>(), t => Assert.True(t.Teeth.Count >= 5));

    [Fact]
    public void Neither_prompt_nor_hint_gives_away_a_word_to_build() =>
        Assert.All(WordTasks.OfType<BuildWordTask>(), t => Assert.DoesNotContain(
            t.Word, $"{t.Prompt} {t.Hint}".Split(' ', '.', ',', '?'), StringComparer.OrdinalIgnoreCase));

    [Fact]
    public void Words_to_match_are_distinct_and_never_given_away() =>
        Assert.All(MatchTasks, t =>
        {
            Assert.Equal(t.Tiles.Count, t.Tiles.Distinct().Count());
            Assert.NotEqual(t.Pictures.Select(p => p.Word), t.Tiles.Where(w => !t.Distractors.Contains(w)));
            Assert.Empty(t.Tiles.Intersect($"{t.Prompt} {t.Hint}".Split(' ', '.', ',', '?'), StringComparer.OrdinalIgnoreCase));
        });

    [Fact]
    public void Words_for_sentences_are_distinct_and_never_given_away() =>
        Assert.All(ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<FillSentencesTask>(), t =>
        {
            Assert.Equal(t.Tiles.Count, t.Tiles.Distinct().Count());
            Assert.NotEqual(t.Sentences.Select(s => s.Word), t.Tiles.Where(w => !t.Distractors.Contains(w)));
        });

    [Fact]
    public void Evidence_stands_in_its_text_and_is_not_given_away() =>
        Assert.All(ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<EvidenceTask>(), t =>
        {
            Assert.True(t.IsPossible, t.Id);
            Assert.All(t.Evidence, line => Assert.DoesNotContain(line.TrimEnd('.', '!', '?'), t.Hint, StringComparison.OrdinalIgnoreCase));
        });

    [Fact]
    public void Every_text_to_point_in_is_used() =>
        Assert.Empty(ContentGraph.SubjectsOfType("Passage").Select(p => p.LocalName())
            .Except(ContentGraph.SubjectsOfType("EvidenceTask").SelectMany(t => ContentGraph.Objects(t, "passage")).Select(p => p.LocalName())));

    [Fact]
    public void A_text_that_is_too_short_or_has_no_evidence_is_refused()
    {
        List<string> violations = Violations("""
            @prefix f: <https://example.org/fundament#> .
            f:tekst a f:Passage ; f:lines ( "En."@da "To."@da ) ; f:titel "x" .
            f:opgave a f:EvidenceTask ; f:passage f:tekst ; f:evidence () .
            """);
        Assert.Contains(violations, m => m.Contains("6 til 12"));
        Assert.Contains(violations, m => m.Contains("titel"));
        Assert.Contains(violations, m => m.Contains("1 til 3 linjer"));
    }

    [Fact]
    public void A_sentence_to_tap_in_is_long_enough_and_written_as_the_log_keeps_it() =>
        Assert.All(ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<SentenceTask>(), t =>
        {
            Assert.True(t.IsPossible, t.Id);
            Assert.Equal(t is PunctuateTask p ? p.Text.Replace($"({p.Mark})", "") : t.Text, t.Format(t.Chosen));
        });

    [Fact]
    public void A_card_belongs_to_one_group() =>
        Assert.All(SortTasks, t => Assert.Equal(t.Cards.Count, t.Cards.Select(c => c.Id).Distinct().Count()));

    [Fact]
    public void A_combination_of_one_thing_or_of_something_not_below_it_is_refused()
    {
        List<string> violations = Violations("""
            @prefix f: <https://example.org/fundament#> .
            f:a a f:Concept . f:b a f:Concept . f:c a f:Concept ; f:requires f:a .
            f:one a f:Concept ; f:requires f:c ; f:combines f:a .
            f:beside a f:Concept ; f:requires f:c ; f:combines f:a, f:b .
            f:good a f:Concept ; f:requires f:b, f:c ; f:combines f:a, f:b .
            """);
        Assert.Contains(violations, m => m.Contains("#one") && m.Contains("mindst to"));
        Assert.Contains(violations, m => m.Contains("#beside") && m.Contains("ikke ligger under"));
        Assert.DoesNotContain(violations, m => m.Contains("#good") && (m.Contains("mindst to") || m.Contains("ikke ligger under")));
    }

    /// <summary>The mark works in every subject, so this one is in mathematics.</summary>
    [Theory]
    [InlineData(" ; f:answerKind f:answer-creation", "TryTask", false)]
    [InlineData("", "TryTask", true)]
    [InlineData(" ; f:answerKind f:answer-creation", "NumberTask", true)]
    [InlineData("", "NumberTask", false)]
    public void Only_a_concept_without_right_answers_has_attempts(string mark, string type, bool isRefused) =>
        Assert.Equal(isRefused, Violations($"""
            @prefix f: <https://example.org/fundament#> .
            f:answer-creation a f:AnswerKind .
            f:test a f:Concept ; f:subject f:Matematik{mark} .
            f:modul-test a f:Module ; f:teaches f:test ; f:tasks ( f:test-et ) .
            f:test-et a f:{type} ; f:exercises f:test .
            """).Any(m => m.Contains("uden facit")));

    [Theory]
    [InlineData("12", false)]
    [InlineData("-0.75", false)]
    [InlineData("\"3/4\"", false)]
    [InlineData("\"3/0\"", true)]
    [InlineData("\"0,7\"", true)]
    [InlineData("1234567890", true)]
    public void An_answer_is_a_number_the_child_can_write(string answer, bool isRefused) =>
        Assert.Equal(isRefused, Violations($"""
            @prefix f: <https://example.org/fundament#> .
            f:test a f:NumberTask ; f:answer {answer} .
            """).Any(m => m.Contains("højst 9 cifre")));

    [Fact]
    public void A_card_without_a_source_is_refused() =>
        Assert.Contains(
            Violations("""
                @prefix f: <https://example.org/fundament#> .
                f:dyr-and a f:Card ; f:label "and" ; f:figure "duck" .
                """),
            m => m.Contains("kilde"));

    [Fact]
    public void Every_recording_is_of_a_text_the_app_reads_aloud() =>
        Assert.Empty(ContentFiles.Paths.Where(p => p.StartsWith(Speech.Folder, StringComparison.Ordinal))
            .Except(ContentFiles.Package.SpokenTexts.Concat(AnimalTexts()).Concat(SubstanceTexts()).Select(Speech.PathOf)));

    /// <summary>A button with a drawing says its name, so a name that is not in the list would never get a recording.</summary>
    [Fact]
    public void Every_fixed_name_of_a_button_is_in_the_list_of_names()
    {
        IEnumerable<string> names = Repository.Components("Fundament.App").Concat(Repository.Components("Fundament.Design"))
            .SelectMany(f => System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(f), "<ActionButton[^>]*? Name=\"(?<name>[^\"@]+)\""))
            .Select(m => m.Groups["name"].Value);

        Assert.Empty(names.Except(ButtonNames.Fixed));
    }

    [Fact]
    public void The_ways_between_concepts_with_a_module_are_among_the_names()
    {
        Assert.Contains("Videre til Plus", ContentFiles.Package.ButtonTexts);
        Assert.Contains("Gå et skridt ned: Tælle", ContentFiles.Package.SpokenTexts);
    }

    private static IEnumerable<string> AnimalTexts() =>
        AnimalTree.Read(TextsIn("tree/"))?.Chosen.SelectMany(AnimalText.Spoken) ?? [];

    private static IEnumerable<string> SubstanceTexts() =>
        SubstanceTable.Read(TextsIn("elements/"))?.Substances.Select(SubstanceText.About) ?? [];

    private static Dictionary<string, string> TextsIn(string folder) =>
        ContentFiles.Paths.Where(p => p.StartsWith(folder, StringComparison.Ordinal)).ToDictionary(p => p, ContentFiles.Read);

    /// <summary>A misspelt mark, such as {eng:Hello}, or one inside another would be shown to the child as it stands.</summary>
    [Fact]
    public void Every_mark_in_a_text_is_understood() =>
        Assert.DoesNotContain(ContentFiles.Package.SpokenTexts.Select(MarkedText.Plain), t => t.Contains('{') || t.Contains('}'));

    [Fact]
    public void A_recording_is_found_by_the_text_without_marks()
    {
        Assert.Equal(Speech.PathOf("En husbåd."), Speech.PathOf("En {a:hus}{b:båd}."));
        Assert.NotEqual(Speech.PathOf("En husbåd."), Speech.PathOf("En husbåd?"));
        Assert.NotEqual(Speech.PathOf("/s/"), Speech.PathOf("s"));
    }

    /// <summary>
    /// The gate for templates: at every size, each one makes calculations whose answer a calculator agrees with,
    /// and whose numbers the child can read in the prompt.
    /// </summary>
    [Fact]
    public void Templates_make_correct_calculations_at_every_size()
    {
        Random random = new(1);
        using System.Data.DataTable calculator = new();
        foreach (Module module in ContentFiles.Package.Modules.Where(m => m.Templates.Count > 0))
        {
            Assert.Equal(module.Sizes.Order().Distinct(), module.Sizes);
            foreach (NumberSize size in module.Sizes.Select(module.SizeUpTo))
            {
                HashSet<string> different = [];
                foreach (CalculationTemplate template in module.Templates)
                {
                    for (int i = 0; i < 40; i++)
                    {
                        NumberTask? task = template.Create(size, random);
                        Assert.True(task is not null, $"{template.Id} has no calculation up to {size.UpTo}");
                        different.Add(task.Id);

                        string calculation = template.CalculationOf(task.Id)!;
                        object result = calculator.Compute(calculation.Replace('−', '-').Replace('·', '*').Replace(':', '/'), null);
                        Assert.Equal(Convert.ToDecimal(result), task.Answer.Value);

                        string[] shown = Numbers(calculation);
                        Assert.True(shown.All(Numbers(task.Prompt).Contains), $"{task.Prompt} does not show {calculation}");
                        Assert.InRange(task.Answer.Value, 1, 999_999);
                        Assert.Equal(task, module.FindTask(task.Id));
                    }
                }

                Assert.True(different.Count >= 8, $"{module.ConceptId} has only {different.Count} calculations up to {size.UpTo}");
            }
        }

        static string[] Numbers(string text) => Regex.Matches(text, "[0-9]+").Select(m => m.Value).ToArray();
    }

    [Fact]
    public void A_module_with_too_few_tasks_and_no_templates_is_refused() =>
        Assert.Contains(
            Violations("""
                @prefix f: <https://example.org/fundament#> .
                f:modul-test a f:Module ; f:teaches f:procent ; f:question "?" ; f:steps ( [ f:text "." ] ) ; f:templates () .
                """),
            m => m.Contains("mindst 8 opgaver"));

    private static IEnumerable<MirrorTask> MirrorTasks =>
        ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<MirrorTask>();

    private static IEnumerable<SortTask> SortTasks =>
        ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<SortTask>();

    private static IEnumerable<MatchWordsTask> MatchTasks =>
        ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<MatchWordsTask>();

    private static IEnumerable<WordTask> WordTasks =>
        ContentFiles.Package.Modules.SelectMany(m => m.Tasks).OfType<WordTask>();

    private static List<string> Violations(string turtle)
    {
        ShaclOptions options = new() { Extensions = [SparqlConstraints.Extension()] };
        ShapesLoad shapes = ShapesGraph.Load(
            new IndexedSource(RdfGraph.Parse(ContentFiles.Read("shapes/fundament-shapes.ttl")).Source), GraphPattern.DefaultGraph, options);
        Assert.True(shapes.Succeeded, string.Join('\n', shapes.Problems.Select(p => p.Message)));

        ValidationOutcome outcome = ShaclValidator.Validate(
            shapes.Shapes!, new IndexedSource(RdfGraph.Parse(turtle).Source), GraphPattern.DefaultGraph, options);
        Assert.True(outcome.Succeeded, string.Join('\n', outcome.Problems.Select(p => p.Message)));

        return outcome.Report!.Results
            .Select(r => $"{r.FocusNode.Value()} {r.Path?.LocalName()}: {string.Join(' ', r.Messages.Select(m => Encoding.UTF8.GetString(m.Lexical)))}")
            .ToList();
    }
}
