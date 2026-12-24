using Fundament.Domain.Content;

namespace Fundament.Tests;

public class MarkedTextTests
{
    [Fact]
    public void Marks_inside_a_word_stay_in_that_word()
    {
        IReadOnlyList<IReadOnlyList<TextRun>> words = MarkedText.Words("Et {b:båd}e{a:hus}. Slut");

        Assert.Equal(3, words.Count);
        Assert.Equal([new("båd", 'b'), new("e", null), new("hus", 'a'), new(".", null)], words[1]);
    }

    [Fact]
    public void Plain_text_is_what_is_read_aloud() =>
        Assert.Equal("Her er hus og båd.", MarkedText.Plain("Her er {a:hus} og {b:båd}."));
}
