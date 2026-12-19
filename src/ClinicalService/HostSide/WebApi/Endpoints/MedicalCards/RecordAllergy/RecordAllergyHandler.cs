using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordAllergy;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.RecordAllergy;

/// <summary>
///     Handles HTTP requests for <see cref="RecordAllergyEndpoint"/>.
/// </summary>
public static class RecordAllergyHandler
{
    /// <summary>
    ///     Records an allergy in the patient's medical card.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromBody] RecordAllergyRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new RecordAllergyCommand(
            patientId,
            userId,
            request.Substance,
            request.Reaction,
            request.IsCritical);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}