using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RelocateFacility;

/// <summary>
///     Handles <see cref="RelocateFacilityCommand"/>.
/// </summary>
public sealed class RelocateFacilityCommandHandler(
    IFacilityService facilityService) : ICommandHandler<RelocateFacilityCommand, FacilityResponse>
{
    /// <inheritdoc />
    public async Task<FacilityResponse> Handle(
        RelocateFacilityCommand request,
        CancellationToken cancellationToken)
    {
        var response = await facilityService.RelocateAsync(
            request.FacilityId,
            request.Address,
            cancellationToken);

        return response;
    }
}