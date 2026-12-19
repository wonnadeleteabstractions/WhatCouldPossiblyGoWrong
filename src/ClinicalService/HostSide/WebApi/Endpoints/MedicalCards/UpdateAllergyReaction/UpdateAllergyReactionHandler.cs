using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.UpdateAllergyReaction;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.UpdateAllergyReaction;

/// <summary>
///     Handles HTTP requests for <see cref="UpdateAllergyReactionEndpoint"/>.
/// </summary>
public static class UpdateAllergyReactionHandler
{
    /// <summary>
    ///     Updates the reaction and criticality of an allergy.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromRoute] Guid allergyId,
        [FromBody] UpdateAllergyReactionRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new UpdateAllergyReactionCommand(
            patientId,
            userId,
            allergyId,
            request.Reaction,
            request.IsCritical);

        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}