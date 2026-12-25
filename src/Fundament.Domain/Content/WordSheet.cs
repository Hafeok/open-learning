namespace Fundament.Domain.Content;

/// <summary>A word on a sheet in front of a mirror. The child turns the sheet and sees what the mirror sees.</summary>
/// <param name="Word">The word to begin with. The child can write another.</param>
/// <param name="IsClear">The sheet is clear plastic, so the word shows on both sides of it. Otherwise it is paper.</param>
public sealed record WordSheet(string Word, bool IsClear)
{
    /// <summary>The longest word that fits on the sheet.</summary>
    public const int MaxLength = 8;
}
