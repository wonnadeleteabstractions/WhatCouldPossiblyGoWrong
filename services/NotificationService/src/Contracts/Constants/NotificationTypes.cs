namespace WhatCouldPossiblyGoWrong.NotificationService.Contracts.Constants;

/// <summary>
///     Defines notification type identifiers.
/// </summary>
public static class NotificationTypes
{
    public const string TestCatalog = "test.catalog";

    public const string ClinicalAccessGranted = "clinical.access-granted";
    public const string ClinicalEmergencyAccess = "clinical.emergency-access";
    public const string ClinicalAccessRevoked = "clinical.access-revoked";
    public const string ClinicalAllergyRecorded = "clinical.allergy-recorded";
    public const string ClinicalCriticalAllergyRecorded = "clinical.critical-allergy-recorded";
    public const string ClinicalVaccinationRecorded = "clinical.vaccination-recorded";
    public const string ClinicalReferralIssued = "clinical.referral-issued";
    public const string ClinicalReferralCancelled = "clinical.referral-cancelled";
    public const string ClinicalEncounterFinished = "clinical.encounter-finished";
    public const string ClinicalReportReady = "clinical.report-ready";
}