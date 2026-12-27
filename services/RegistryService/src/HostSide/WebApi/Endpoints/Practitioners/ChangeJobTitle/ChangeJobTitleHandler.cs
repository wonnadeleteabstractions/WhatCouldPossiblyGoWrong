using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ChangeJobTitle;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Practitioners.ChangeJobTitle;

/// <summary>
///     Handles HTTP requests for <see cref="ChangeJobTitleEndpoint"/>.
/// </summary>
public static class ChangeJobTitleHandler
{
    /// <summary>
    ///     Change the position held in an ongoing employment.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid practitionerId,
        [FromRoute] Guid employmentId,
        [FromBody] ChangeJobTitleRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new ChangeJobTitleCommand(
            practitionerId,
            employmentId,
            request.JobTitle);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}