using System.Text.Json;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Reports;

/// <summary>
///     Clinical records a report is rendered from, as returned by the ClinicalService API.
/// </summary>
public sealed record ReportSourceData(
    MedicalCardResponse? MedicalCard = null,
    EncounterResponse? Encounter = null,
    ReferralResponse? Referral = null)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    ///     Serializes the records to JSON.
    /// </summary>
    public string Serialize() => JsonSerializer.Serialize(this, JsonOptions);

    /// <summary>
    ///     Reads records serialized by <see cref="Serialize"/>.
    /// </summary>
    public static ReportSourceData? Deserialize(string json) =>
        JsonSerializer.Deserialize<ReportSourceData>(json, JsonOptions);
}