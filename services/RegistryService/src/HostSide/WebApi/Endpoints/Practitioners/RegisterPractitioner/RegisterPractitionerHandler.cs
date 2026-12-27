using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RegisterPractitioner;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.RegisterPractitioner;

/// <summary>
///     Handles HTTP requests for <see cref="RegisterPractitionerEndpoint"/>.
/// </summary>
public static class RegisterPractitionerHandler
{
    /// <summary>
    ///     Add a practitioner to the registry.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromBody] RegisterPractitionerRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RegisterPractitionerCommand(
            request.UserId,
            request.FirstName,
            request.LastName,
            request.Profession,
            request.LicenseNumber,
            request.Specialities ?? []);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}