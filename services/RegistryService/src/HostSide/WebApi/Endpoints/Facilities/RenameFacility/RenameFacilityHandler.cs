using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenameFacility;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.RenameFacility;

/// <summary>
///     Handles HTTP requests for <see cref="RenameFacilityEndpoint"/>.
/// </summary>
public static class RenameFacilityHandler
{
    /// <summary>
    ///     Change the official name of a facility.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid facilityId,
        [FromBody] RenameFacilityRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RenameFacilityCommand(
            facilityId,
            request.Name);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}