using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RelocateFacility;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.RelocateFacility;

/// <summary>
///     Handles HTTP requests for <see cref="RelocateFacilityEndpoint"/>.
/// </summary>
public static class RelocateFacilityHandler
{
    /// <summary>
    ///     Move a facility to a new address.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid facilityId,
        [FromBody] AddressRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RelocateFacilityCommand(
            facilityId,
            request);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}