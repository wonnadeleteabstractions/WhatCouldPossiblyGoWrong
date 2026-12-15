using WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Enums;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Notifications;

/// <summary>
///     Definition of a kind of in-app notification.
/// </summary
public sealed record NotificationDefinition(
    NotificationSeverity Severity,
    string TemplateKey,
    string? Link);

/// <summary>
///     Known kinds of in-app notifications.
/// </summary>
public static class NotificationCatalog
{
    public static readonly IReadOnlyDictionary<string, NotificationDefinition> Definitions =
        new Dictionary<string, NotificationDefinition>
        {
            { NotificationTypes.TestCatalog, new NotificationDefinition(NotificationSeverity.Low, "test-catalog", null) }
        };

    /// <summary>
    ///     Returns the definition of a known type.
    /// </summary>
    public static NotificationDefinition GetDefinition(string type)
    {
        Definitions.TryGetValue(type, out var definition);

        return definition ?? throw new InvalidOperationException(
            $"Notification definition for type '{type}' not found.");
    }
}