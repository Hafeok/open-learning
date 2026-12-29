using Fundament.Domain.Learning;

namespace Fundament.Tests;

public sealed class PlacesTests
{
    private static Places Again(Places places) => Places.Parse(places.ToString());

    [Fact]
    public void The_step_the_task_and_the_answer_are_kept()
    {
        Places places = new();
        places.Read("skelet", 9);
        places.Try("minus", "8-3");
        places.Write("minus", "a=b;c 5%");

        Places read = Again(places);
        Assert.Equal(new Places.Place("skelet", 9, IsReading: true), read.Of("skelet"));
        Assert.Equal(new Places.Place("minus", Task: "8-3", Draft: "a=b;c 5%"), read.Of("minus"));
        Assert.Equal("minus", read.Latest);
        Assert.Null(read.Of("plus").Step);
    }

    [Fact]
    public void The_answer_waits_during_the_explanation_and_is_gone_at_another_task()
    {
        Places places = new();
        places.Try("minus", "1");
        places.Write("minus", "99");
        places.Read("minus", 0);
        places.Try("minus", "1");
        Assert.Equal("99", places.Of("minus").Draft);

        places.Try("minus", "2");
        Assert.Null(places.Of("minus").Draft);
    }

    [Fact]
    public void The_way_back_holds_two_steps_down_and_ends_at_the_task()
    {
        Places places = new();
        places.Open("gange", null);
        places.Try("gange", "1");
        Assert.True(places.Open("plus", "gange"));
        Assert.False(places.Open("plus", "gange")); // A reload is not a new need for help.
        Assert.True(places.Open("taelle", "plus"));

        places = Again(places);
        Assert.Equal("gange", places.Latest);

        places.Open("plus", null);
        Assert.Equal(("gange", null), (places.Of("plus").From, places.Of("taelle").From));

        places.Open("gange", null);
        Assert.Null(places.Of("plus").From);
        Assert.True(places.Open("plus", "gange"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("=;a;=3;b=c=d")]
    public void What_cannot_be_read_is_left_out(string? kept) => Assert.Null(Places.Parse(kept).Latest);
}
