using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ActivatePractitioner;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.ActivatePractitioner;

/// <summary>
///     Handles HTTP requests for <see cref="ActivatePractitionerEndpoint"/>.
/// </summary>
public static class ActivatePractitionerHandler
{
    /// <summary>
    ///     Allow a deactivated practitioner to work again.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid practitionerId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new ActivatePractitionerCommand(
            practitionerId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}