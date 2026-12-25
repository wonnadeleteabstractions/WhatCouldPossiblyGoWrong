using WhatCouldPossiblyGoWrong.ReportService.Domain.Enums;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Reports;

/// <summary>
///     PDF templates of the reports, kept by the static service.
/// </summary>
public static class ReportTemplates
{
    public const string MedicalCard = "medical-card.pdf";
    public const string VisitSummary = "visit-summary.pdf";
    public const string Referral = "referral.pdf";
    public const string ContentType = "application/pdf";

    /// <summary>
    ///     Returns the template file name of the report type.
    /// </summary>
    public static string TemplateOf(ReportType type) => type switch
    {
        ReportType.MedicalCard => MedicalCard,
        ReportType.VisitSummary => VisitSummary,
        ReportType.Referral => Referral,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown report type.")
    };

    /// <summary>
    ///     Returns the file name the report is downloaded under, e.g. "visit-summary-0193....pdf".
    /// </summary>
    public static string FileNameOf(ReportType type, Guid exportId) =>
        $"{Path.GetFileNameWithoutExtension(TemplateOf(type))}-{exportId:N}.pdf";
}