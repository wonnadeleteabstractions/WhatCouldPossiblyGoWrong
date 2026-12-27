using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenamePractitioner;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.RenamePractitioner;

/// <summary>
///     Handles HTTP requests for <see cref="RenamePractitionerEndpoint"/>.
/// </summary>
public static class RenamePractitionerHandler
{
    /// <summary>
    ///     Change the name of a practitioner.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid practitionerId,
        [FromBody] RenamePractitionerRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RenamePractitionerCommand(
            practitionerId,
            request.FirstName,
            request.LastName);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}