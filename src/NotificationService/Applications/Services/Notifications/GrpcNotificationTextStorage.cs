using Microsoft.Extensions.Logging;
using System.Text.Json;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Storage;
using WhatCouldPossiblyGoWrong.StaticService.Contracts;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Notifications;

/// <summary>
///     Loads notification texts from the static service.
/// </summary>
public sealed class GrpcNotificationTextStorage(
    StaticFileClient files,
    StaticContentCache cache,
    ILogger<GrpcNotificationTextStorage> logger) : INotificationTextStorage
{
    private const string FileName = "notifications.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    /// <inheritdoc />
    public async ValueTask<NotificationText> RenderAsync(
        string type,
        IReadOnlyDictionary<string, string> data,
        CancellationToken cancellationToken)
    {
        var texts = await cache.GetOrLoadAsync(
            "notification-texts",
            token => LoadAsync(token),
            cancellationToken);

        if (!texts.TryGetValue(type, out var template))
        {
            throw new InvalidOperationException($"Notification text for type '{type}' not found.");
        }

        return new NotificationText(
            PlaceholderSubstitution.Apply(template.Title, data, htmlEncode: false),
            PlaceholderSubstitution.Apply(template.Content, data, htmlEncode: false));
    }

    private async Task<IReadOnlyDictionary<string, NotificationText>> LoadAsync(
        CancellationToken cancellationToken)
    {
        var json = await files.GetTextAsync(
            StaticCollections.NotificationTemplates,
            FileName,
            cancellationToken);

        logger.LogInformation(
    "Loaded notification templates. Length: {Length}, First characters: {Prefix}",
    json.Length,
    json[..Math.Min(json.Length, 10)]);

        var file = JsonSerializer.Deserialize<TextsFile>(json, JsonOptions)
            ?? throw new InvalidOperationException($"Static file '{FileName}' is empty.");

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