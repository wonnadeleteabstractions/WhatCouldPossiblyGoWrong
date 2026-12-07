namespace WhatCouldPossiblyGoWrong.NotificationService.Contracts.Responses;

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