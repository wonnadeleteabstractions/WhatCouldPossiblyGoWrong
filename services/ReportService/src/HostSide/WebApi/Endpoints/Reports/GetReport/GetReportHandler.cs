using System.Globalization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Queries.GetReport;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ReportService.HostSide.WebApi.Endpoints.Reports.GetReport;

/// <summary>
///     Handles HTTP requests for <see cref="GetReportEndpoint"/>.
/// </summary>
public static class GetReportHandler
{
    private const int RetryAfterSeconds = 3;

    /// <summary>
    ///     Ready: 302 to a short-lived download URL. Pending: 202 with the status and Retry-After. Failed: 200 with the reason.
    ///     With redirect=false (browser apps that cannot read a cross-origin redirect) the body is always
    ///     <see cref="Contracts.Responses.ReportDownloadResponse"/> with the URL instead of the redirect.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid exportId,
        [FromQuery] bool? redirect,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var query = new GetReportQuery(
            exportId,
            userId);

        var response = await sender.Send(query, cancellationToken);

        var isPending = response.Export.Status == nameof(ReportExportStatus.Pending);

        if (isPending)
        {
            httpContext.Response.Headers.RetryAfter = RetryAfterSeconds.ToString(CultureInfo.InvariantCulture);
        }

        if (redirect == false)
        {
            return isPending
                ? Results.Accepted(value: response)
                : Results.Ok(response);
        }

        if (response.DownloadUrl is not null)
        {
            return Results.Redirect(response.DownloadUrl);
        }

        return isPending
            ? Results.Accepted(value: response.Export)
            : Results.Ok(response.Export);
    }
}