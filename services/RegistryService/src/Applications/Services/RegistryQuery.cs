using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Services;

/// <summary>
///     Helpers shared by the registry services.
/// </summary>
internal static class RegistryQuery
{
    /// <summary>Escape character used in ILIKE patterns.</summary>
    public const string LikeEscape = "\\";

    /// <summary>
    ///     Builds an ILIKE pattern that matches the text anywhere, treating '%' and '_' literally.
    /// </summary>
    public static string Contains(string text)
    {
        var escaped = text.Trim()
            .Replace(LikeEscape, LikeEscape + LikeEscape, StringComparison.Ordinal)
            .Replace("%", LikeEscape + "%", StringComparison.Ordinal)
            .Replace("_", LikeEscape + "_", StringComparison.Ordinal);

        return $"%{escaped}%";
    }

    /// <summary>
    ///     Parses an enum by name, ignoring case; numeric values are rejected.
    /// </summary>
    public static TEnum ParseEnum<TEnum>(string value, string name)
        where TEnum : struct, Enum
    {
        if (!string.IsNullOrWhiteSpace(value)
            && !char.IsDigit(value.Trim()[0])
            && Enum.TryParse<TEnum>(value.Trim(), ignoreCase: true, out var result)
            && Enum.IsDefined(result))
        {
            return result;
        }

        throw new BadRequestException(
            $"{name} '{value}' is invalid. Allowed values: {string.Join(", ", Enum.GetNames<TEnum>())}.");
    }
}