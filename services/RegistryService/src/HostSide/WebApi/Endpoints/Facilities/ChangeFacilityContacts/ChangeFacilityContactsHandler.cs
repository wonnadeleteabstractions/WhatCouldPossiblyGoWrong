using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ChangeFacilityContacts;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;

namespace WhatCouldPossiblyGoWrong.RegistryService.HostSide.WebApi.Endpoints.Facilities.ChangeFacilityContacts;

/// <summary>
///     Handles HTTP requests for <see cref="ChangeFacilityContactsEndpoint"/>.
/// </summary>
public static class ChangeFacilityContactsHandler
{
    /// <summary>
    ///     Change the contact details of a facility.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid facilityId,
        [FromBody] ChangeFacilityContactsRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new ChangeFacilityContactsCommand(
            facilityId,
            request.PhoneNumber,
            request.Email);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}