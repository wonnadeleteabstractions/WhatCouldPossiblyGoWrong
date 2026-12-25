using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Queries.GetReport;

/// <summary>
///     Handles <see cref="GetReportQuery"/>.
/// </summary>
public sealed class GetReportQueryHandler(
    IReportExportService reportExportService,
    TimeProvider timeProvider) : IQueryHandler<GetReportQuery, ReportDownloadResponse>
{
    /// <inheritdoc />
    public async Task<ReportDownloadResponse> Handle(
        GetReportQuery request,
        CancellationToken cancellationToken)
    {
        return await reportExportService.GetAsync(
            request.ExportId,
            request.RequesterId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}