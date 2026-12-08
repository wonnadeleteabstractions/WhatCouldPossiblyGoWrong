namespace WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;

/// <summary>
///     Represents a notification response.
/// </summary>
public sealed record NotificationResponse(
    Guid Id,
    Guid RecipientUserId,
    string Title,
    string Content,
    string Severity,
    string Status,
    Guid SourceId,
    string? SourceType,
    string? TemplateKey,
    IReadOnlyDictionary<string, string> Data,
    bool IsRead,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt,
    DateTimeOffset? ReadAt,
    DateTimeOffset? DismissedAt);