using Fundament.Domain.Curriculum;

namespace Fundament.App.Components;

/// <summary>Which of the design system's five colours, with its shape, a subject has. A family shares one.</summary>
public static class SubjectColour
{
    public static string Of(Subject subject) => (subject.Family?.Id ?? subject.Id) switch
    {
        "family-sprog" or "Sprog" => "language",
        "family-natur" or "Fysik" => "physics",
        "family-mennesker" => "society",
        "family-haender" => "craft",
        _ => "math",
    };
}
