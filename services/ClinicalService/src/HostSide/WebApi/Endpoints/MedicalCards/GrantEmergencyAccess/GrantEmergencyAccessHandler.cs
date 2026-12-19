using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.GrantEmergencyAccess;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.GrantEmergencyAccess;

/// <summary>
///     Handles HTTP requests for <see cref="GrantEmergencyAccessEndpoint"/>.
/// </summary>
public static class GrantEmergencyAccessHandler
{
    /// <summary>
    ///     Takes emergency access to a patient's medical card for 24 hours. Requires a reason and is logged.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromBody] GrantEmergencyAccessRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new GrantEmergencyAccessCommand(
            patientId,
            userId,
            request.Reason);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}