using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ResumeFacility;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.ResumeFacility;

/// <summary>
///     Handles HTTP requests for <see cref="ResumeFacilityEndpoint"/>.
/// </summary>
public static class ResumeFacilityHandler
{
    /// <summary>
    ///     Resume operation of a suspended facility.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid facilityId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new ResumeFacilityCommand(
            facilityId);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}