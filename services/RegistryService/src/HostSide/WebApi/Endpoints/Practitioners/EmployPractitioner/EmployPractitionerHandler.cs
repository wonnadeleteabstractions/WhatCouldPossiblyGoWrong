using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.EmployPractitioner;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.EmployPractitioner;

/// <summary>
///     Handles HTTP requests for <see cref="EmployPractitionerEndpoint"/>.
/// </summary>
public static class EmployPractitionerHandler
{
    /// <summary>
    ///     Employ a practitioner at a facility.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid practitionerId,
        [FromBody] EmployPractitionerRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new EmployPractitionerCommand(
            practitionerId,
            request.FacilityId,
            request.JobTitle,
            request.StartsOn);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}