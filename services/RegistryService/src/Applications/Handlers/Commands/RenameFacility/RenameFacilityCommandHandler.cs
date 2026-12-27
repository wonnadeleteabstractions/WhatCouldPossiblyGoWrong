using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenameFacility;

/// <summary>
///     Handles <see cref="RenameFacilityCommand"/>.
/// </summary>
public sealed class RenameFacilityCommandHandler(
    IFacilityService facilityService) : ICommandHandler<RenameFacilityCommand, FacilityResponse>
{
    /// <inheritdoc />
    public async Task<FacilityResponse> Handle(
        RenameFacilityCommand request,
        CancellationToken cancellationToken)
    {
        var response = await facilityService.RenameAsync(
            request.FacilityId,
            request.Name,
            cancellationToken);

        return response;
    }
}