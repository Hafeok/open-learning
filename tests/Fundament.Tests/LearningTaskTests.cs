using Fundament.Domain.Content;

namespace Fundament.Tests;

public class LearningTaskTests
{
    [Theory]
    [InlineData("12", true)]
    [InlineData("012", true)]
    [InlineData("13", false)]
    [InlineData("-12", false)]
    [InlineData("", false)]
    public void A_number_is_judged_by_its_value(string answer, bool correct) =>
        Assert.Equal(correct, new NumberTask("t", "gange", "", "", "", 12).IsCorrect(answer));

    [Theory]
    [InlineData("-12", true)]
    [InlineData("12", false)]
    [InlineData("-", false)]
    public void A_number_below_zero_needs_its_minus(string answer, bool correct) =>
        Assert.Equal(correct, new NumberTask("t", "negative-tal", "", "", "", -12).IsCorrect(answer));

    [Theory]
    [InlineData("3/4", "3/4", true)]
    [InlineData("3/4", "6/8", true)]
    [InlineData("3/4", "0,75", true)]
    [InlineData("3/4", "4/3", false)]
    [InlineData("0.7", "0,7", true)]
    [InlineData("0.7", "0,70", true)]
    [InlineData("0.7", "0,07", false)]
    [InlineData("0.7", "7", false)]
    [InlineData("0.7", "0,", false)]
    [InlineData("3/4", "3/", false)]
    [InlineData("3/4", "3/0", false)]
    [InlineData("2", "4/2", true)]
    [InlineData("-0.5", "-1/2", true)]
    public void Every_way_to_write_the_same_number_is_correct(string written, string answer, bool correct) =>
        Assert.Equal(correct, new NumberTask("t", "broeker", "", "", "", Numeral.Parse(written)!.Value).IsCorrect(answer));

    [Theory]
    [InlineData("8/12", true)]
    [InlineData("2/3", false)]
    [InlineData("16/24", false)]
    public void An_exact_fraction_must_be_written_just_so(string answer, bool correct) =>
        Assert.Equal(correct, new NumberTask("t", "broeker", "", "", "", Numeral.Parse("8/12")!.Value) { IsExact = true }.IsCorrect(answer));

    [Theory]
    [InlineData("0", "2", "1/4", "3/2", "0 1/4 1/2 3/4 1 5/4 3/2 7/4 2")]
    [InlineData("-0.4", "0.4", "0.1", "0.3", "-0,4 -0,3 -0,2 -0,1 0 0,1 0,2 0,3 0,4")]
    [InlineData("0", "2", "1/6", "3/2", "0 1/6 1/3 1/2 2/3 5/6 1 7/6 4/3 3/2 5/3 11/6 2")]
    public void The_ticks_are_written_like_the_step(string from, string to, string step, string answer, string ticks)
    {
        LineTask task = new("t", "broeker", "", "", "", Read(answer), Read(from), Read(to), Read(step), [Read(from), Read(to)]);
        Assert.Equal(ticks.Split(' '), task.Ticks.Select(t => $"{t}"));
        Assert.True(task.IsPossible);
        Assert.True(task.CanShow($"{task.Answer}"));

        static Numeral Read(string text) => Numeral.Parse(text)!.Value;
    }

    [Fact]
    public void One_decimal_or_fraction_gives_the_whole_module_its_key()
    {
        Assert.True(ModuleOf("3", "0.5") is { HasDecimalAnswers: true, HasFractionAnswers: false });
        Assert.True(ModuleOf("3", "1/2") is { HasDecimalAnswers: false, HasFractionAnswers: true });

        static Module ModuleOf(params string[] answers) => new(
            "broeker", "", [], [.. answers.Select(a => new NumberTask($"t{a}", "broeker", "", "", "", Numeral.Parse(a)!.Value))]);
    }

    [Fact]
    public void One_answer_below_zero_gives_the_whole_module_a_minus_key()
    {
        Assert.True(ModuleOf(3, -2).HasNegativeAnswers);
        Assert.False(ModuleOf(3, 0).HasNegativeAnswers);

        static Module ModuleOf(params int[] answers) =>
            new("negative-tal", "", [], [.. answers.Select(a => new NumberTask($"t{a}", "negative-tal", "", "", "", a))]);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("2000", "2000")]
    [InlineData("25000", "25.000")]
    [InlineData("100000", "100.000")]
    [InlineData("1000000", "1.000.000")]
    [InlineData("-", "−")]
    [InlineData("-5", "−5")]
    [InlineData("-2000", "−2000")]
    [InlineData("-25000", "−25.000")]
    [InlineData("0,", "0,")]
    [InlineData("12500,12345", "12.500,12345")]
    [InlineData("3/", "3/")]
    [InlineData("1/25000", "1/25.000")]
    public void Long_numbers_are_shown_in_groups_of_three(string digits, string shown) =>
        Assert.Equal(shown, NumberTask.Show(digits));

    [Theory]
    [InlineData(2, 6, true)]
    [InlineData(3, 4, true)]
    [InlineData(4, 3, true)]
    [InlineData(3, 5, false)]
    [InlineData(1, 12, false)]
    public void Every_shape_on_the_board_with_the_right_number_of_cells_is_correct(int rows, int columns, bool correct) =>
        Assert.Equal(correct, new GridTask("t", "gange", "", "", "", 12).IsCorrect(GridTask.Format(rows, columns)));

    [Theory]
    [InlineData(12, true)]
    [InlineData(24, true)]
    [InlineData(7, false)]
    [InlineData(22, false)]
    public void A_grid_task_must_fit_on_the_board(int cells, bool possible) =>
        Assert.Equal(possible, new GridTask("t", "gange", "", "", "", cells).IsPossible);

    [Theory]
    [InlineData(70, 0, 100, 10, true)]
    [InlineData(75, 0, 100, 10, false)] // No tick
    [InlineData(100, 0, 100, 10, false)] // Written there already
    [InlineData(70, 0, 105, 10, false)] // The line does not end at a tick
    [InlineData(50, 0, 100, 25, false)] // Too few ticks
    [InlineData(7, 0, 100, 1, false)] // Too many
    [InlineData(7, 0, 100, 0, false)]
    public void A_number_line_must_have_a_tick_for_its_answer(int answer, int from, int to, int step, bool possible) =>
        Assert.Equal(possible, new LineTask("t", "tallinje", "", "", "", answer, from, to, step, [from, to]).IsPossible);

    [Theory]
    [InlineData("70", true)]
    [InlineData("7", false)]
    [InlineData("", false)]
    public void A_place_on_the_line_is_judged_by_its_number(string answer, bool correct) =>
        Assert.Equal(correct, new LineTask("t", "tallinje", "", "", "", 70, 0, 100, 10, [0, 100]).IsCorrect(answer));

    private static PointTask Points(PlanePoint[] points, PlanePoint[] given) =>
        new("t", "koordinatsystem", "", "", "", points, new(-5, 5, 1), new(0, 50, 10), given);

    [Theory]
    [InlineData("(-2; 30), (3; 0)", true)]
    [InlineData("(3; 0), (-2; 30)", true)] // The order they were placed in does not matter
    [InlineData("(3; 0)", false)]
    [InlineData("(3; 0), (3; 0)", false)]
    [InlineData("(0; 3), (30; -2)", false)]
    [InlineData("", false)]
    public void Points_are_judged_by_where_they_are(string answer, bool correct) =>
        Assert.Equal(correct, Points([new(3, 0), new(-2, 30)], []).IsCorrect(answer));

    [Fact]
    public void Points_must_be_different_and_have_a_crossing()
    {
        Assert.True(Points([new(3, 10)], [new(3, 20)]).IsPossible);
        Assert.False(Points([], []).IsPossible);
        Assert.False(Points([new(3, 15)], []).IsPossible);
        Assert.False(Points([new(6, 10)], []).IsPossible);
        Assert.False(Points([new(3, 10)], [new(3, 10)]).IsPossible);
        Assert.False((Points([new(3, 10)], []) with { Across = new(0, 4, 1) }).IsPossible); // Few enough to guess
    }

    [Fact]
    public void Wrong_points_are_read_back_but_not_points_from_another_plane()
    {
        PointTask task = Points([new(3, 10)], []);
        Assert.Equal([new PlanePoint(-1, 40)], task.Read(PointTask.Format([new(-1, 40)])));
        Assert.False(task.CanShow("(9; 10)"));
        Assert.False(task.CanShow("(1; 10), (2; 10)"));
    }

    [Fact]
    public void Tiles_to_order_are_the_same_tiles_in_an_order_that_does_not_change()
    {
        OrderTask task = new("t", "sammenligne-tal", "", "", "", ["8", "19", "80", "91"]);
        Assert.Equal(task.Order.Order(), task.Tiles.Order());
        Assert.Equal(task.Tiles, new OrderTask("t", "sammenligne-tal", "", "", "", ["8", "19", "80", "91"]).Tiles);
        Assert.True(task.IsCorrect("8, 19, 80, 91"));
        Assert.False(task.IsCorrect("91, 80, 19, 8"));
        Assert.False(task.IsCorrect("8, 19, 80"));
    }

    [Theory]
    [InlineData("mod uret, med uret, mod uret, med uret", true)]
    [InlineData("med uret, mod uret, med uret, mod uret", false)]
    [InlineData("mod uret, med uret, mod uret", false)]
    public void Gears_that_touch_turn_opposite_ways(string answer, bool correct) =>
        Assert.Equal(correct, new GearTask("t", "tandhjul", "", "", "", [12, 10, 14, 10, 12]).IsCorrect(answer));

    [Theory]
    [InlineData("sol: sol, mus: mus", true)]
    [InlineData("sol: mus, mus: sol", false)]
    [InlineData("sol: sol, mus: hus", false)]
    [InlineData("sol: sol", false)]
    public void Every_picture_needs_its_own_word(string answer, bool correct) =>
        Assert.Equal(
            correct,
            new MatchWordsTask("t", "laese-ord", "", "", "", [new("sol", "sun"), new("mus", "mouse")], ["hus"]).IsCorrect(answer));

    [Theory]
    [InlineData("Det er en ko. En kat og en mus.", true)]
    [InlineData("Det og en ko. En kat er en mus.", false)]
    [InlineData("Det er en ko.", false)]
    public void Every_sentence_needs_its_own_word(string answer, bool correct)
    {
        FillSentencesTask task = new(
            "t", "smaa-ord", "", "", "", [new("Det _ en ko.", "er", "cow"), new("En kat _ en mus.", "og", "cat")], ["i"]);
        Assert.Equal(correct, task.IsCorrect(answer));
        Assert.Equal(["er", "i", "og"], task.Tiles);
        Assert.Equal(("Det", "en ko."), (task.Sentences[0].Before, task.Sentences[0].After));
    }

    private static EvidenceTask Evidence(params string[] lines) =>
        new("t", "regne-det-ud", "", "", "", new Passage(["A.", "B.", "C.", "D.", "E.", "F."]), lines);

    [Fact]
    public void Lines_are_judged_by_which_they_are_and_not_by_the_order_they_were_pointed_at()
    {
        EvidenceTask task = Evidence("B.", "E.");
        Assert.True(task.IsCorrect(task.Format(["E.", "B."])));
        Assert.False(task.IsCorrect(task.Format(["B.", "C."])));
        Assert.False(task.IsCorrect("B."));
        Assert.Equal(["B.", "C."], task.Read(task.Format(["C.", "B."])));
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("; f:readAlone true", false)]
    public void A_text_the_child_must_read_alone_is_not_among_the_spoken_texts(string field, bool spoken)
    {
        ContentPackage package = ContentPackage.Read([$"""
            @prefix f: <https://example.org/fundament#> .
            f:modul-a a f:Module ; f:teaches f:a ; f:question "Q?" ; f:steps ( [ f:text "S." ] ) ; f:tasks ( f:o ) .
            f:t a f:Passage ; f:lines ( "A." "B." ) {field} .
            f:o a f:EvidenceTask ; f:exercises f:a ; f:prompt "P" ; f:hint "H" ; f:because "F" ; f:passage f:t ; f:evidence ( "B." ) .
            """]);
        Assert.Equal(spoken, package.ModuleTexts.Contains("A."));
        Assert.True(package.ModuleFor("a")!.Tasks.Single().IsCorrect("B."));
    }

    [Theory]
    [InlineData("B.")] // Too few
    [InlineData("B. / X.")] // A line that is gone
    [InlineData("E. / B.")]
    [InlineData("")]
    public void Lines_from_a_text_that_has_changed_are_not_shown(string answer) =>
        Assert.False(Evidence("B.", "E.").CanShow(answer));

    [Fact]
    public void Evidence_must_stand_in_a_text_of_different_lines()
    {
        Assert.True(Evidence("B.").IsPossible);
        Assert.False(Evidence("X.").IsPossible);
        Assert.False(Evidence().IsPossible);
        Assert.False(Evidence("A.", "B.", "C.", "D.").IsPossible);
        Assert.False((Evidence("B.") with { Passage = new Passage(["A.", "B.", "B.", "D.", "E.", "F."]) }).IsPossible);
        Assert.False((Evidence("B.") with { Passage = new Passage(["A.", "B."]) }).IsPossible);
    }

    [Theory]
    [InlineData(MirrorSide.Right, "..#/###")]
    [InlineData(MirrorSide.Left, "..#/###")]
    [InlineData(MirrorSide.Down, "###/#..")]
    [InlineData(MirrorSide.Up, "###/#..")]
    public void A_mirror_turns_the_figure_across_itself(MirrorSide side, string image)
    {
        MirrorTask task = new("t", "spejling", "", "", "", new MirrorBoard(["#..", "###"], side));
        Assert.True(task.IsCorrect(image));
        Assert.False(task.IsCorrect("#../###"));
        Assert.Equal(image, MirrorBoard.Format(task.Board.Parse(image)));
    }

    [Fact]
    public void The_pictures_in_a_kaleidoscope_go_all_the_way_round() =>
        Assert.All(Kaleidoscope.Angles, degrees =>
        {
            Assert.Equal(360, degrees * Kaleidoscope.Pictures(degrees));
            Assert.Equal(180, degrees * Kaleidoscope.Axes(degrees));
        });

    [Fact]
    public void An_answer_from_another_board_is_not_shown_again() =>
        Assert.DoesNotContain(true, new MirrorBoard(["#..", "###"], MirrorSide.Right).Parse("##/##").Cast<bool>());

    /// <summary>The child can go back to an answer, so every form must be able to lay out what the log keeps.</summary>
    [Fact]
    public void Every_answer_in_the_content_can_be_shown_again() =>
        Assert.All(ContentFiles.Package.Modules.SelectMany(m => m.Tasks).Where(t => t is not TryTask), task => // A TryTask is only finished, so no answer is kept.
        {
            string answer = task switch
            {
                WordTask t => WordTask.Format(t.Parts),
                NumberTask t => $"{t.Answer}",
                GridTask => GridTask.Format(1, 1),
                LineTask t => $"{t.Answer}",
                PointTask t => PointTask.Format(t.Points),
                OrderTask t => OrderTask.Format(t.Order),
                GearTask t => GearTask.Format(Enumerable.Range(1, t.Teeth.Count - 1).Select(GearTask.TurnsClockwise)),
                MirrorTask t => MirrorBoard.Format(t.Board.ImageCells),
                SortTask t => t.Format(c => t.Groups.Index().First(g => g.Item.Cards.Contains(c)).Index),
                MatchWordsTask t => t.Format(t.Pictures.Select(p => p.Word)),
                FillSentencesTask t => t.Format(t.Sentences.Select(s => s.Word)),
                EvidenceTask t => t.Format(t.Evidence),
                SentenceTask t => t.Format(t.Chosen),
                TryTask => "", // It has no answer. The log only keeps that the child is done.
                _ => throw new InvalidOperationException($"No answer for {task.GetType().Name}"),
            };
            Assert.True(task.CanShow(answer), $"{task.Id}: {answer}");
        });

    [Fact]
    public void A_wrong_answer_is_read_back_as_he_gave_it()
    {
        SortTask sort = new("t", "dyregrupper", "", "", "",
            [new("Fugle", [new("a", "and", ""), new("u", "ugle", "")]), new("Pattedyr", [new("k", "ko", "")])]);
        MatchWordsTask match = new("t", "laese-ord", "", "", "", [new("sol", ""), new("mus", "")], ["hus"]);
        FillSentencesTask fill = new("t", "smaa-ord", "", "", "",
            [new("Må jeg få _ is?", "en", ""), new("Det _ en ko.", "er", "")], ["en is"]);

        Assert.Equal([1, 1, 1], sort.Read(sort.Format(_ => 1)));
        Assert.Equal(["hus", "sol"], match.Read(match.Format(["hus", "sol"])));
        Assert.Equal(["er", "en"], fill.Read(fill.Format(["er", "en"])));
    }

    [Theory]
    [InlineData("[Katten] sover på en [stol].", true)]
    [InlineData("[Katten] sover på en stol.", false)]
    [InlineData("[Katten] [sover] på en [stol].", false)]
    [InlineData("[Musen] sover på en [stol].", false)]
    [InlineData("", false)]
    public void The_right_words_must_be_marked_and_no_others(string answer, bool correct)
    {
        MarkWordsTask task = new("t", "navneord", "", "", "", "[Katten] sover på en [stol].");
        Assert.Equal(correct, task.IsCorrect(answer));
        Assert.Equal("Katten sover på en stol.", task.Heard);
        Assert.Equal("stol.", task.Show(4, task.Chosen));
    }

    [Theory]
    [InlineData("Det regner. Bilen er våd.", true)]
    [InlineData("Det regner bilen er våd.", false)]
    [InlineData("Det. Regner bilen er våd.", false)]
    [InlineData("Det regner. bilen er våd.", false)] // The capital letter follows the full stop
    public void A_full_stop_goes_where_a_sentence_ends(string answer, bool correct)
    {
        PunctuateTask task = new("t", "punktum", "", "", "", "Det regner. Bilen er våd.", ".");
        Assert.Equal(correct, task.IsCorrect(answer));
        Assert.Equal("Det regner bilen er våd", task.Format(new HashSet<int>()));
        Assert.Equal([0, 4], task.Read("Det. Regner bilen er våd."));
        Assert.Equal("Det regner bilen er våd", task.Heard);
    }

    [Theory]
    [InlineData("Jeg tror, at det regner, og bilen er våd.", true)]
    [InlineData("Jeg tror at det regner, og bilen er våd.", true)]
    [InlineData("Jeg tror, at det regner og bilen er våd.", false)]
    [InlineData("Jeg tror at, det regner, og bilen er våd.", false)]
    public void A_comma_can_be_up_to_the_writer(string answer, bool correct)
    {
        PunctuateTask task = new("t", "komma", "", "", "", "Jeg tror(,) at det regner, og bilen er våd.", ",");
        Assert.Equal(correct, task.IsCorrect(answer));
        Assert.Equal("Jeg tror at det regner og bilen er våd.", task.Heard);
        Assert.False(task.CanChoose(8));
    }

    [Theory]
    [InlineData("bi+hus")]
    [InlineData("hus+hus")]
    [InlineData("hus")]
    [InlineData("")]
    public void An_answer_to_a_task_that_has_changed_is_not_shown(string answer) =>
        Assert.False(new BuildWordTask("t", "sammensatte-ord", "", "", "", "husbåd", ["hus", "båd"], ["sol"]).CanShow(answer));
}
