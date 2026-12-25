using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.RequestReport;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ReportService.HostSide.WebApi.Endpoints.Reports.RequestReport;

/// <summary>
///     Handles HTTP requests for <see cref="RequestReportEndpoint"/>.
/// </summary>
public static class RequestReportHandler
{
    /// <summary>
    ///     Requests a PDF report of the patient's records.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromBody] RequestReportRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new RequestReportCommand(
            patientId,
            userId,
            request.Type,
            request.SubjectId);

        var response = await sender.Send(command, cancellationToken);

        return Results.AcceptedAtRoute(
            EndpointName.GetReport,
            new { exportId = response.ExportId },
            response);
    }
}