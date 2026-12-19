using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.GrantAccess;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.GrantAccess;

/// <summary>
///     Handles HTTP requests for <see cref="GrantAccessEndpoint"/>.
/// </summary>
public static class GrantAccessHandler
{
    /// <summary>
    ///     Grants a doctor access to the current user's medical card until the given time.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromBody] GrantAccessRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new GrantAccessCommand(
            userId,
            request.DoctorId,
            request.ExpiresAt);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}