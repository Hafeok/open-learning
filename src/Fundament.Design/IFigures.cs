namespace Fundament.Design;

/// <summary>Where a component finds a drawing. The app answers from the approved content.</summary>
public interface IFigures
{
    /// <summary>The svg of a figure by its name, or null when there is none.</summary>
    string? FigureMarkup(string? figure);
}
