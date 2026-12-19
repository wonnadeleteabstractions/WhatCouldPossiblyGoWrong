using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetMedicalCard;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.GetMedicalCard;

/// <summary>
///     Handles HTTP requests for <see cref="GetMedicalCardEndpoint"/>.
/// </summary>
public static class GetMedicalCardHandler
{
    /// <summary>
    ///     Returns a patient's medical card (the patient or a practitioner with active access).
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var query = new GetMedicalCardQuery(
            patientId,
            userId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}