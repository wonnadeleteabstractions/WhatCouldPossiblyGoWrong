using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ReactivateAllergy;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.ReactivateAllergy;

/// <summary>
///     Handles HTTP requests for <see cref="ReactivateAllergyEndpoint"/>.
/// </summary>
public static class ReactivateAllergyHandler
{
    /// <summary>
    ///     Marks a resolved allergy as active again.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromRoute] Guid allergyId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new ReactivateAllergyCommand(
            patientId,
            userId,
            allergyId);

        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}