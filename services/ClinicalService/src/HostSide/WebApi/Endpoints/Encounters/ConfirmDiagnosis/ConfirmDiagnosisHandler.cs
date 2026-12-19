using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ConfirmDiagnosis;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.ConfirmDiagnosis;

/// <summary>
///     Handles HTTP requests for <see cref="ConfirmDiagnosisEndpoint"/>.
/// </summary>
public static class ConfirmDiagnosisHandler
{
    /// <summary>
    ///     Confirms a provisional diagnosis.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid encounterId,
        [FromRoute] Guid diagnosisId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new ConfirmDiagnosisCommand(
            encounterId,
            userId,
            diagnosisId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}