using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenewFacilityLicense;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.RenewFacilityLicense;

/// <summary>
///     Handles HTTP requests for <see cref="RenewFacilityLicenseEndpoint"/>.
/// </summary>
public static class RenewFacilityLicenseHandler
{
    /// <summary>
    ///     Replace the license a facility operates under.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid facilityId,
        [FromBody] RenewLicenseRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RenewFacilityLicenseCommand(
            facilityId,
            request.LicenseNumber);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}