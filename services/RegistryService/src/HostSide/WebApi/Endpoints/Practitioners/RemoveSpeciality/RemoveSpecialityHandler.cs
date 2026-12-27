using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RemoveSpeciality;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.RemoveSpeciality;

/// <summary>
///     Handles HTTP requests for <see cref="RemoveSpecialityEndpoint"/>.
/// </summary>
public static class RemoveSpecialityHandler
{
    /// <summary>
    ///     Remove a medical speciality from a practitioner.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid practitionerId,
        [FromRoute] string speciality,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RemoveSpecialityCommand(
            practitionerId,
            speciality);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}