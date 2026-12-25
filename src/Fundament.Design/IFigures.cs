using System.Diagnostics.CodeAnalysis;

namespace Fundament.Design;

/// <summary>Where <see cref="Components.Figure"/> finds a drawing. The app answers from the approved content.</summary>
public interface IFigures
{
    /// <summary>Whether there is a figure of this name.</summary>
    bool HasFigure([NotNullWhen(true)] string? figure);

    /// <summary>The svg of a figure that was read before, so it can be shown at once. Otherwise null.</summary>
    string? FigureInMemory(string? figure);

    /// <summary>The svg of a figure, or null when there is none or it cannot be read.</summary>
    Task<string?> ReadFigureAsync(string? figure);
}
