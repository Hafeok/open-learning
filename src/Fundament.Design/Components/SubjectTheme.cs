using Fundament.Domain.Curriculum;

namespace Fundament.Design.Components;

/// <summary>The classes that show which subject something belongs to: its own colours, and the shape of its family.</summary>
public static class SubjectTheme
{
    public static string Of(Subject subject) => $"theme-{subject.Id} shape-{subject.Family?.Id}";

    /// <summary>For a whole screen of one subject.</summary>
    public static string Screen(Subject? subject) => subject is null ? "" : $"app-in-subject {Of(subject)}";
}
