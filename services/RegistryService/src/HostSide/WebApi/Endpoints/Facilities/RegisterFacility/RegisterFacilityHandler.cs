using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RegisterFacility;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.RegisterFacility;

/// <summary>
///     Handles HTTP requests for <see cref="RegisterFacilityEndpoint"/>.
/// </summary>
public static class RegisterFacilityHandler
{
    /// <summary>
    ///     Add a facility to the registry.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromBody] RegisterFacilityRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RegisterFacilityCommand(
            request.Name,
            request.Type,
            request.LicenseNumber,
            request.Address,
            request.PhoneNumber,
            request.Email);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}