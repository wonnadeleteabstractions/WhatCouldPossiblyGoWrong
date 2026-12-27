using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenewPractitionerLicense;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.RenewPractitionerLicense;

/// <summary>
///     Handles HTTP requests for <see cref="RenewPractitionerLicenseEndpoint"/>.
/// </summary>
public static class RenewPractitionerLicenseHandler
{
    /// <summary>
    ///     Replace the professional license of a practitioner.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid practitionerId,
        [FromBody] RenewLicenseRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RenewPractitionerLicenseCommand(
            practitionerId,
            request.LicenseNumber);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}