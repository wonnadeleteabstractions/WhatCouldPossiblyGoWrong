using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.CloseFacility;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.CloseFacility;

/// <summary>
///     Handles HTTP requests for <see cref="CloseFacilityEndpoint"/>.
/// </summary>
public static class CloseFacilityHandler
{
    /// <summary>
    ///     Permanently close a facility.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid facilityId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new CloseFacilityCommand(
            facilityId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}