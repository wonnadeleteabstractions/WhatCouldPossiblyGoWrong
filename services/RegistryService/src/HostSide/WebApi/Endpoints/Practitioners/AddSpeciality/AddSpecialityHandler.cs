using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.AddSpeciality;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.AddSpeciality;

/// <summary>
///     Handles HTTP requests for <see cref="AddSpecialityEndpoint"/>.
/// </summary>
public static class AddSpecialityHandler
{
    /// <summary>
    ///     Add a medical speciality to a doctor.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid practitionerId,
        [FromBody] AddSpecialityRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new AddSpecialityCommand(
            practitionerId,
            request.Speciality);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}