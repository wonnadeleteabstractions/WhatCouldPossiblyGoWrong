using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.SuspendFacility;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.SuspendFacility;

/// <summary>
///     Handles HTTP requests for <see cref="SuspendFacilityEndpoint"/>.
/// </summary>
public static class SuspendFacilityHandler
{
    /// <summary>
    ///     Temporarily stop a facility from operating.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid facilityId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new SuspendFacilityCommand(
            facilityId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}