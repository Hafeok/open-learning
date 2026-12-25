namespace Fundament.Domain.Content;

/// <summary>Where a fact comes from: what it backs, and the page that says so.</summary>
/// <param name="Read">When someone opened the page and saw that it says so. Null when nobody has yet.</param>
public sealed record Source(string Claim, string Title, string Url, DateOnly? Read)
{
    /// <summary>Whose page it is, such as lex.dk.</summary>
    public string Site => new Uri(Url).Host is var host && host.StartsWith("www.", StringComparison.Ordinal) ? host[4..] : host;
}
