using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RefuteDiagnosis;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.RefuteDiagnosis;

/// <summary>
///     Handles HTTP requests for <see cref="RefuteDiagnosisEndpoint"/>.
/// </summary>
public static class RefuteDiagnosisHandler
{
    /// <summary>
    ///     Rules a diagnosis out.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid encounterId,
        [FromRoute] Guid diagnosisId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new RefuteDiagnosisCommand(
            encounterId,
            userId,
            diagnosisId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}