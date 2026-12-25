using WhatCouldPossiblyGoWrong.ReportService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ReportService.HostSide.WebApi.Endpoints.Reports.RequestReport;

/// <summary>
///     Maps the endpoint: requests a PDF report of the patient's records; it is generated in the background.
/// </summary>
public sealed class RequestReportEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.RequestReport, RequestReportHandler.Handle)
            .WithName(EndpointName.RequestReport)
            .WithTags(EndpointTag.Reports)
            .Produces<ReportExportAcceptedResponse>(StatusCodes.Status202Accepted)
            .RequireAuthorization();
    }
}