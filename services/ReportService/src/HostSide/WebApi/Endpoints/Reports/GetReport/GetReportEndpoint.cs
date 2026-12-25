using WhatCouldPossiblyGoWrong.ReportService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ReportService.HostSide.WebApi.Endpoints.Reports.GetReport;

/// <summary>
///     Maps the endpoint: redirects to the report once it is ready; until then returns the export status.
/// </summary>
public sealed class GetReportEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetReport, GetReportHandler.Handle)
            .WithName(EndpointName.GetReport)
            .WithTags(EndpointTag.Reports)
            .Produces(StatusCodes.Status302Found)
            .Produces<ReportExportResponse>(StatusCodes.Status202Accepted)
            .Produces<ReportExportResponse>()
            .RequireAuthorization();
    }
}