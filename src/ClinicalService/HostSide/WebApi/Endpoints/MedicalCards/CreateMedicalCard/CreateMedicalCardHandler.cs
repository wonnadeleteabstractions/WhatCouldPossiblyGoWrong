using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.CreateMedicalCard;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.CreateMedicalCard;

/// <summary>
///     Handles HTTP requests for <see cref="CreateMedicalCardEndpoint"/>.
/// </summary>
public static class CreateMedicalCardHandler
{
    /// <summary>
    ///     Opens a medical card for the current user (returns the existing one if it is already open).
    /// </summary>
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new CreateMedicalCardCommand(
            userId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}