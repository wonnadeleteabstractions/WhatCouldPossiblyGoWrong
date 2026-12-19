using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.StartEncounter;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.StartEncounter;

/// <summary>
///     Handles HTTP requests for <see cref="StartEncounterEndpoint"/>.
/// </summary>
public static class StartEncounterHandler
{
    /// <summary>
    ///     Starts an encounter with a referral; the referral is marked as used.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromBody] StartEncounterRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new StartEncounterCommand(
            request.PatientId,
            userId,
            request.FacilityId,
            request.ReferralId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}