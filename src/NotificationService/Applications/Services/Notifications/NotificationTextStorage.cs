using System.Text.Json;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Templates;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Storage;

/// <summary>
///     Represents the rendered title and content of a notification.
/// </summary>
public sealed record NotificationText(
    string Title,
    string Content);

/// <summary>
///     Provides notification text rendering from the embedded <c>en.json</c>.
/// </summary>
public static class NotificationTextStorage
{
    private const string ResourceName = "Notifications.Templates.en.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private static readonly Lazy<IReadOnlyDictionary<string, NotificationText>> Texts = new(Load);

    /// <summary>
    ///     Renders notification text using the specified data.
    /// </summary>
    public static NotificationText Render(
        string type,
        IReadOnlyDictionary<string, string> data)
    {
        if (!Texts.Value.TryGetValue(type, out var template))
        {
            throw new InvalidOperationException($"Notification text for type '{type}' not found.");
        }

        return new NotificationText(
            PlaceholderSubstitution.Apply(template.Title, data, htmlEncode: false),
            PlaceholderSubstitution.Apply(template.Content, data, htmlEncode: false));
    }

    private static IReadOnlyDictionary<string, NotificationText> Load()
    {
        using var stream = typeof(NotificationTextStorage).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' not found.");

        var file = JsonSerializer.Deserialize<TextsFile>(stream, JsonOptions)
            ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' is empty.");

        return file.Texts.ToDictionary(
            pair => pair.Key,
            pair => new NotificationText(
                Required(pair.Key, "title", pair.Value.Title),
                Required(pair.Key, "body", pair.Value.Body)),
            StringComparer.Ordinal);
    }

    private static string Required(string type, string field, string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException($"Notification text '{type}' has no '{field}'.")
            : value;

    private sealed record TextsFile(Dictionary<string, TextEntry> Texts);

    private sealed record TextEntry(string? Title, string? Body);
}