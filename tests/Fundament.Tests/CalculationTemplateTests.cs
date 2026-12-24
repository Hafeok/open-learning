using Fundament.Domain.Content;

namespace Fundament.Tests;

public class CalculationTemplateTests
{
    private static readonly CalculationTemplate Division = new(
        "dele-lige", "dele", "{a · b} : {a} + {c}", "{a} deler {a · b}, plus {c}. {stykke}?", "10 gange {a} er {10 · a}.", "{stykke} = {svar}.",
        new Dictionary<char, NumberRange> { ['a'] = new(2, 10) });

    [Theory]
    [InlineData("2 + 3 · 4", 14)]
    [InlineData("(2 + 3) · 4", 20)]
    [InlineData("20 − 5 − 3", 12)]
    [InlineData("12 : 3 · 2", 8)]
    [InlineData("2 · 3 + 12 : 4 − 1", 8)]
    [InlineData("17 % 5", 2)]
    [InlineData("(17 − 17 % 5) : 5", 3)]
    [InlineData("3 % 5", null)]
    [InlineData("3 − 5 + 4", null)]
    [InlineData("5 − 5", null)]
    [InlineData("7 : 2", null)]
    [InlineData("99999 · 99999", null)]
    public void Multiplication_and_division_go_first_and_no_number_on_the_way_is_unknown(string text, int? result) =>
        Assert.Equal(result, Arithmetic.Parse(text).Evaluate(new Dictionary<char, int>()));

    [Theory]
    [InlineData("2 +")]
    [InlineData("(2 + 3")]
    [InlineData("2 3")]
    [InlineData("2 - 3")]
    [InlineData("")]
    public void What_is_not_a_calculation_is_refused(string text) => Assert.Throws<FormatException>(() => Arithmetic.Parse(text));

    [Fact]
    public void A_task_can_be_made_again_from_its_id()
    {
        NumberTask task = Division.Find("dele-lige_3_4_5")!;

        Assert.Equal("dele-lige_3_4_5", task.Id);
        Assert.Equal("dele", task.ConceptId);
        Assert.Equal(9, task.Answer);
        Assert.Equal("3 deler 12, plus 5. 12 : 3 + 5?", task.Prompt);
        Assert.Equal("10 gange 3 er 30.", task.Hint);
        Assert.Equal("12 : 3 + 5 = 9.", task.Because);
        Assert.Equal("12 : 3 + 5", Division.CalculationOf(task.Id));
    }

    [Theory]
    [InlineData("dele-lige")]
    [InlineData("dele-lige_3_4")]
    [InlineData("dele-lige_3_4_x")]
    [InlineData("dele-lige_0_4_5")]
    [InlineData("dele_3_4_5")]
    public void An_id_from_elsewhere_gives_no_task(string id) => Assert.Null(Division.Find(id));

    [Theory]
    [InlineData(0, 10)]
    [InlineData(50, 100)]
    [InlineData(1000, 2000)]
    public void The_largest_number_he_meets_is_of_the_size(int above, int upTo)
    {
        Random random = new(1);
        for (int i = 0; i < 200; i++)
        {
            NumberTask task = Division.Create(new NumberSize(above, upTo), random)!;
            int[] numbers = task.Id.Split('_').Skip(1).Select(int.Parse).ToArray();
            int largest = new[] { numbers[0] * numbers[1], numbers[2], numbers[1] + numbers[2] }.Max();

            Assert.InRange(largest, above + 1, upTo);
            Assert.InRange(numbers[0], 2, 10);
            Assert.Equal(task, Division.Find(task.Id, new NumberSize(above, upTo)));
            Assert.Null(Division.Find(task.Id, new NumberSize(upTo, upTo * 2)));
        }
    }

    [Fact]
    public void A_template_without_numbers_of_the_size_gives_no_task() => Assert.Null(Division.Create(new NumberSize(0, 3), new Random(1)));

    [Fact]
    public void The_templates_take_turns_and_a_solved_task_comes_back_only_when_there_are_no_others()
    {
        CalculationTemplate plus = new("p", "plus", "{a} + {b}", "", "", "", new Dictionary<char, NumberRange>());
        CalculationTemplate minus = new("m", "plus", "{a + b} − {a}", "", "", "", new Dictionary<char, NumberRange>());
        Calculations practice = new([plus, minus], new NumberSize(0, 5), new Random(1));

        LearningTask first = practice.Next(null, _ => false)!;
        LearningTask second = practice.Next(first, _ => false)!;
        Assert.StartsWith("p_", first.Id);
        Assert.StartsWith("m_", second.Id);
        Assert.StartsWith("p_", practice.Next(second, _ => false)!.Id);

        HashSet<string> solved = [];
        for (LearningTask? task = first; solved.Add(task!.Id); task = practice.Next(task, t => solved.Contains(t.Id)))
        {
        }

        // 2+2, 2+3 and 3+2, in both templates.
        Assert.Equal(6, solved.Count);
    }

    [Fact]
    public void Written_tasks_start_over_and_leave_out_what_is_solved()
    {
        NumberTask[] tasks = [.. Enumerable.Range(1, 3).Select(i => new NumberTask($"t{i}", "plus", "", "", "", i))];
        TaskList practice = new(tasks);

        Assert.Equal("t1", practice.Next(null, _ => false)!.Id);
        Assert.Equal("t1", practice.Next(tasks[2], _ => false)!.Id);
        Assert.Equal("t3", practice.Next(tasks[0], t => t.Id == "t2")!.Id);
        Assert.Null(practice.Next(tasks[0], _ => true));
    }
}
