using WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Aggregates;

namespace WhatCouldPossiblyGoWrong.ReportService.Contracts.Mappers;

/// <summary>
///     Maps report exports to their response representation.
/// </summary>
public static class ReportExportMapper
{
    /// <summary>
    ///     Maps a report export to its response representation.
    /// </summary>
    public static ReportExportResponse ToResponse(this ReportExport reportExport) =>
        new(
            reportExport.Id.Value,
            reportExport.PatientId.Value,
            reportExport.RequestedBy.Value,
            reportExport.Type.ToString(),
            reportExport.SubjectId?.Value,
            reportExport.Status.ToString(),
            reportExport.FailureReason?.Value,
            reportExport.RequestedAt.Value,
            reportExport.CompletedAt?.Value);
}