using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.EndEmployment;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.EndEmployment;

/// <summary>
///     Handles HTTP requests for <see cref="EndEmploymentEndpoint"/>.
/// </summary>
public static class EndEmploymentHandler
{
    /// <summary>
    ///     End an ongoing employment on the specified day.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid practitionerId,
        [FromRoute] Guid employmentId,
        [FromBody] EndEmploymentRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new EndEmploymentCommand(
            practitionerId,
            employmentId,
            request.EndsOn);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}