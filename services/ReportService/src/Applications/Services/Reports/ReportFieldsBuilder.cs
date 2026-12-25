using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Aggregates;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Reports;

/// <summary>
///     Builds the form field values of the report templates from clinical records.
/// </summary>
public static class ReportFieldsBuilder
{
    public const int MaxAllergies = 8;
    public const int MaxVaccinations = 8;
    public const int MaxDiagnoses = 5;

    private const string ActiveStatus = "Active";
    private const string EnteredInErrorStatus = "EnteredInError";
    private const string RefutedCertainty = "Refuted";

    /// <summary>
    ///     Fields of "medical-card.pdf".
    /// </summary>
    public static Dictionary<string, string?> MedicalCard(
        MedicalCardResponse medicalCard,
        ReportExport export,
        string appName,
        DateTimeOffset generatedAt)
    {
        var fields = Common(export, appName, generatedAt);

        fields["MedicalCardNumber"] = ReportFormat.Number(medicalCard.Id);
        fields["CardCreatedAt"] = ReportFormat.Date(medicalCard.CreatedAt);
        fields["BloodType"] = medicalCard.BloodType is { } bloodType ? ReportFormat.BloodType(bloodType) : "Not recorded";

        var criticalAllergies = medicalCard.Allergies
            .Where(a => a.Status == ActiveStatus && a.IsCritical)
            .Select(a => a.Substance)
            .ToList();

        fields["CriticalAllergiesNotice"] = criticalAllergies.Count > 0
            ? string.Join(", ", criticalAllergies)
            : "None recorded";

        var allergies = medicalCard.Allergies
            .Where(a => a.Status != EnteredInErrorStatus)
            .OrderByDescending(a => a.Status == ActiveStatus)
            .ThenByDescending(a => a.IsCritical)
            .ThenByDescending(a => a.RecordedAt)
            .Take(MaxAllergies)
            .ToList();

        for (var i = 0; i < allergies.Count; i++)
        {
            var allergy = allergies[i];
            var prefix = $"Allergy{i + 1}";

            fields[$"{prefix}Substance"] = allergy.Substance;
            fields[$"{prefix}Reaction"] = allergy.Reaction;
            fields[$"{prefix}Criticality"] = allergy.IsCritical ? "Critical" : "Non-critical";
            fields[$"{prefix}Status"] = ReportFormat.Status(allergy.Status);
            fields[$"{prefix}RecordedAt"] = ReportFormat.Date(allergy.RecordedAt);
        }

        var vaccinations = medicalCard.Vaccinations
            .Where(v => !v.IsEnteredInError)
            .OrderByDescending(v => v.AdministeredAt)
            .Take(MaxVaccinations)
            .ToList();

        for (var i = 0; i < vaccinations.Count; i++)
        {
            var vaccination = vaccinations[i];
            var prefix = $"Vaccination{i + 1}";

            fields[$"{prefix}Vaccine"] = vaccination.Vaccine;
            fields[$"{prefix}Dose"] = vaccination.Dose.ToString(System.Globalization.CultureInfo.InvariantCulture);
            fields[$"{prefix}AdministeredAt"] = ReportFormat.Date(vaccination.AdministeredAt);
        }

        return fields;
    }

    /// <summary>
    ///     Fields of "visit-summary.pdf".
    /// </summary>
    public static Dictionary<string, string?> VisitSummary(
        EncounterResponse encounter,
        ReportExport export,
        string appName,
        DateTimeOffset generatedAt)
    {
        var fields = Common(export, appName, generatedAt);

        fields["EncounterNumber"] = ReportFormat.Number(encounter.Id);
        fields["StartedAt"] = ReportFormat.DateTime(encounter.StartedAt);
        fields["FinishedAt"] = encounter.FinishedAt is { } finishedAt ? ReportFormat.ShortDateTime(finishedAt) : null;
        fields["EncounterStatus"] = ReportFormat.Status(encounter.Status);
        fields["CaseName"] = encounter.CaseName;
        fields["ReferralNumber"] = encounter.ReferralId is { } referralId ? ReportFormat.Number(referralId) : null;
        fields["Complaints"] = encounter.Complaints;
        fields["VitalSigns"] = encounter.Vitals;
        fields["ClinicalNotes"] = encounter.Notes;

        var diagnoses = encounter.Diagnoses
            .OrderByDescending(d => d.IsPrimary)
            .ThenBy(d => d.Certainty == RefutedCertainty)
            .ThenBy(d => d.CreatedAt)
            .Take(MaxDiagnoses)
            .ToList();

        for (var i = 0; i < diagnoses.Count; i++)
        {
            var diagnosis = diagnoses[i];
            var prefix = $"Diagnosis{i + 1}";

            fields[$"{prefix}Icd10Code"] = diagnosis.Icd10Code;
            fields[$"{prefix}Name"] = diagnosis.Name;
            fields[$"{prefix}Certainty"] = ReportFormat.Status(diagnosis.Certainty);
            fields[$"{prefix}Primary"] = diagnosis.IsPrimary ? "Primary" : "Secondary";
            fields[$"{prefix}CreatedAt"] = ReportFormat.Date(diagnosis.CreatedAt);
        }

        return fields;
    }

    /// <summary>
    ///     Fields of "referral.pdf".
    /// </summary>
    public static Dictionary<string, string?> Referral(
        ReferralResponse referral,
        ReportExport export,
        string appName,
        DateTimeOffset generatedAt)
    {
        var fields = Common(export, appName, generatedAt);

        fields["ReferralNumber"] = ReportFormat.Number(referral.Id);
        fields["IssuedAt"] = ReportFormat.DateTime(referral.IssuedAt);
        fields["Speciality"] = referral.Speciality;
        fields["ValidUntil"] = ReportFormat.DateTime(referral.ValidUntil);
        fields["ReferralReason"] = referral.Reason;
        fields["ReferralStatus"] = referral.Status == ActiveStatus && (referral.IsExpired || referral.ValidUntil <= generatedAt)
            ? "Expired"
            : ReportFormat.Status(referral.Status);

        return fields;
    }

    private static Dictionary<string, string?> Common(
        ReportExport export,
        string appName,
        DateTimeOffset generatedAt) =>
        new(StringComparer.Ordinal)
        {
            ["AppName"] = appName,
            ["DocumentId"] = ReportFormat.Number(export.Id.Value),
            ["GeneratedAt"] = ReportFormat.DateTime(generatedAt)
        };
}