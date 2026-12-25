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
            { NotificationTypes.TestCatalog, new NotificationDefinition(NotificationSeverity.Low, "test-catalog", null) },
            { NotificationTypes.ClinicalAccessGranted, new NotificationDefinition(NotificationSeverity.Medium, "clinical-access-granted", null) },
            { NotificationTypes.ClinicalEmergencyAccess, new NotificationDefinition(NotificationSeverity.High, "clinical-emergency-access", null) },
            { NotificationTypes.ClinicalAccessRevoked, new NotificationDefinition(NotificationSeverity.Low, "clinical-access-revoked", null) },
            { NotificationTypes.ClinicalAllergyRecorded, new NotificationDefinition(NotificationSeverity.Medium, "clinical-allergy-recorded", null) },
            { NotificationTypes.ClinicalCriticalAllergyRecorded, new NotificationDefinition(NotificationSeverity.High, "clinical-critical-allergy-recorded", null) },
            { NotificationTypes.ClinicalVaccinationRecorded, new NotificationDefinition(NotificationSeverity.Low, "clinical-vaccination-recorded", null) },
            { NotificationTypes.ClinicalReferralIssued, new NotificationDefinition(NotificationSeverity.Medium, "clinical-referral-issued", null) },
            { NotificationTypes.ClinicalReferralCancelled, new NotificationDefinition(NotificationSeverity.Medium, "clinical-referral-cancelled", null) },
            { NotificationTypes.ClinicalEncounterFinished, new NotificationDefinition(NotificationSeverity.Low, "clinical-encounter-finished", null) },
            { NotificationTypes.ClinicalReportReady, new NotificationDefinition(NotificationSeverity.Low, "clinical-report-ready", null) }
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