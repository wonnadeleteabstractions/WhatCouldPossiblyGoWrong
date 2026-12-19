using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkDiagnosisAsPrimary;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.MarkDiagnosisAsPrimary;

/// <summary>
///     Handles HTTP requests for <see cref="MarkDiagnosisAsPrimaryEndpoint"/>.
/// </summary>
public static class MarkDiagnosisAsPrimaryHandler
{
    /// <summary>
    ///     Makes the diagnosis the main diagnosis of the encounter.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid encounterId,
        [FromRoute] Guid diagnosisId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new MarkDiagnosisAsPrimaryCommand(
            encounterId,
            userId,
            diagnosisId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}