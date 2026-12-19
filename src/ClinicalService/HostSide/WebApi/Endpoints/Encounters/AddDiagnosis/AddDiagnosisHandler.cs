using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.AddDiagnosis;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.AddDiagnosis;

/// <summary>
///     Handles HTTP requests for <see cref="AddDiagnosisEndpoint"/>.
/// </summary>
public static class AddDiagnosisHandler
{
    /// <summary>
    ///     Establishes a diagnosis. The first diagnosis automatically becomes primary.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid encounterId,
        [FromBody] AddDiagnosisRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new AddDiagnosisCommand(
            encounterId,
            userId,
            request.Icd10Code,
            request.Name,
            request.Certainty,
            request.IsPrimary);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}