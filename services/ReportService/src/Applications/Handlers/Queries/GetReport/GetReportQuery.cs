using WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Queries.GetReport;

/// <summary>
///     Query to get a report export and, once it is ready, its download URL.
/// </summary>
public sealed record GetReportQuery(
    Guid ExportId,
    Guid RequesterId) : IQuery<ReportDownloadResponse>;