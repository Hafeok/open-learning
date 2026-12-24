using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Fundament.Domain.Learning;

/// <summary>
/// The ids of the profiles. An id is the same on every device and says nothing about the child, so a backup never
/// mixes two children.
/// </summary>
/// <remarks>
/// Until 2026-12-23 a profile was only a number, profil-1, on every device. Such a number is made unique by the
/// device that wrote it. Every device works out the same id from the same events, so an old backup still finds its profile.
/// </remarks>
public static class Profiles
{
    private const string Prefix = "profil-";

    public static string New() => Prefix + Guid.NewGuid().ToString("N");

    /// <summary>Whether an id is one that <see cref="New"/> or <see cref="Unique"/> gives.</summary>
    public static bool IsUnique(string profile) =>
        profile.StartsWith(Prefix, StringComparison.Ordinal) && Guid.TryParseExact(profile.AsSpan(Prefix.Length), "N", out _);

    /// <summary>Whether a profile is only a number.</summary>
    public static bool IsNumbered(string profile) =>
        profile.StartsWith(Prefix, StringComparison.Ordinal)
        && int.TryParse(profile.AsSpan(Prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out _);

    /// <summary>The unique id of a numbered profile that belongs to a device.</summary>
    public static string Unique(string device, string numbered) =>
        Prefix + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes($"{device}/{numbered}")).AsSpan(0, 16));

    /// <summary>
    /// The unique ids of the numbered profiles in one log or one backup. The events of a number were one profile there,
    /// also when they came from several devices, so they stay together: in the profile that already holds some of them,
    /// otherwise in that of the device with the most events.
    /// </summary>
    public static IReadOnlyDictionary<string, string> UniqueIds(
        IEnumerable<LearningEvent> events, IEnumerable<LearningEvent> here)
    {
        Dictionary<Guid, string> holders = here.ToDictionary(e => e.Id, e => e.Profile);
        return events.Where(e => IsNumbered(e.Profile)).GroupBy(e => e.Profile).ToDictionary(
            numbered => numbered.Key,
            numbered => MostCommon(numbered.Select(e => holders.GetValueOrDefault(e.Id)).OfType<string>())
                ?? MostCommon(numbered.Select(e => Unique(e.Device, e.Profile)))!);
    }

    private static string? MostCommon(IEnumerable<string> ids) => ids
        .GroupBy(id => id)
        .OrderByDescending(g => g.Count())
        .ThenBy(g => g.Key, StringComparer.Ordinal)
        .FirstOrDefault()?.Key;
}
