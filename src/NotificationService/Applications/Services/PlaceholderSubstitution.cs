using System.Net;
using System.Text.RegularExpressions;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Storage;

/// <summary>
///     Provides placeholder substitution for text templates.
/// </summary>
public static partial class PlaceholderSubstitution
{
    /// <summary>
    ///     Replaces placeholders with model values.
    /// </summary
    public static string Apply(
        string text,
        IReadOnlyDictionary<string, string> model,
        bool htmlEncode)
    {
        return Placeholder().Replace(text, match =>
        {
            var key = match.Groups["key"].Value;

            if (!model.TryGetValue(key, out var value))
            {
                throw new InvalidOperationException($"Placeholder '{key}' has no model value.");
            }

            return htmlEncode ? WebUtility.HtmlEncode(value) : value;
        });
    }

    [GeneratedRegex(@"\{\{\s*(?<key>\w+)\s*\}\}", RegexOptions.CultureInvariant)]
    private static partial Regex Placeholder();
}