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

    [Fact]
    public void Words_in_another_language_know_it() =>
        Assert.Equal(
            [new("Thank", null, "en"), new("you", null, "en"), new("!", null)],
            MarkedText.Words("Sig {en:Thank you}!").Skip(1).SelectMany(w => w));

    [Theory]
    [InlineData("Et {a:hus} og {b:båd}.", "Et hus og båd.")]
    [InlineData("Sig {en:Thank you}!", "Sig {en:Thank you}!")]
    [InlineData("{en:Hello}  {en:you} er {a:hej} på {de:Deutsch}", "{en:Hello you} er hej på {de:Deutsch}")]
    [InlineData("{en:cat} {de:Katze}, {fr:chat}", "{en:cat} {de:Katze}, {fr:chat}")]
    [InlineData("s{en:t}op", "s{en:t}op")]
    public void The_voices_only_get_the_marks_for_languages(string text, string expected)
    {
        Assert.Equal(expected, MarkedText.Spoken(text));
        Assert.Equal(expected, MarkedText.Spoken(expected));
    }

    [Fact]
    public void A_text_marked_from_end_to_end_can_be_taken_apart()
    {
        Assert.Equal(("en", "He _ fast."), MarkedText.Unwrap("{en:He _ fast.}"));
        Assert.Equal((null, "{en:He} løber."), MarkedText.Unwrap("{en:He} løber."));
        Assert.Equal("{en:He runs fast.}", new GapSentence("He _ fast.", "runs", "boy", "en").Whole);
    }

    [Fact]
    public void Another_language_needs_a_recording_of_its_own()
    {
        Assert.NotEqual(Speech.PathOf("Rose"), Speech.PathOf("{de:Rose}"));
        Assert.True(Speech.NeedsRecording("Sig {en:Hello}."));
        Assert.False(Speech.NeedsRecording("Sig {a:hej}."));
    }
}
