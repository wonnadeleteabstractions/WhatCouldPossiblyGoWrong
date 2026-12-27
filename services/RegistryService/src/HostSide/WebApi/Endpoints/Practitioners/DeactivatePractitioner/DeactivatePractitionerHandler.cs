using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.DeactivatePractitioner;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.DeactivatePractitioner;

/// <summary>
///     Handles HTTP requests for <see cref="DeactivatePractitionerEndpoint"/>.
/// </summary>
public static class DeactivatePractitionerHandler
{
    /// <summary>
    ///     Deactivate a practitioner and end their ongoing employments.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid practitionerId,
        [FromBody] DeactivatePractitionerRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new DeactivatePractitionerCommand(
            practitionerId,
            request.EndsOn);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}