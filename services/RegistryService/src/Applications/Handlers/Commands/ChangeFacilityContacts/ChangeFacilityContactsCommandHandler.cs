using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ChangeFacilityContacts;

/// <summary>
///     Handles <see cref="ChangeFacilityContactsCommand"/>.
/// </summary>
public sealed class ChangeFacilityContactsCommandHandler(
    IFacilityService facilityService) : ICommandHandler<ChangeFacilityContactsCommand, FacilityResponse>
{
    /// <inheritdoc />
    public async Task<FacilityResponse> Handle(
        ChangeFacilityContactsCommand request,
        CancellationToken cancellationToken)
    {
        var response = await facilityService.ChangeContactsAsync(
            request.FacilityId,
            request.PhoneNumber,
            request.Email,
            cancellationToken);

        return response;
    }
}