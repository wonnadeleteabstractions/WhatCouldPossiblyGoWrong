using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ResolveAllergy;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.ResolveAllergy;

/// <summary>
///     Handles HTTP requests for <see cref="ResolveAllergyEndpoint"/>.
/// </summary>
public static class ResolveAllergyHandler
{
    /// <summary>
    ///     Marks an allergy as resolved.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromRoute] Guid allergyId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new ResolveAllergyCommand(
            patientId,
            userId,
            allergyId);

        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}