using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenewFacilityLicense;

/// <summary>
///     Handles <see cref="RenewFacilityLicenseCommand"/>.
/// </summary>
public sealed class RenewFacilityLicenseCommandHandler(
    IFacilityService facilityService) : ICommandHandler<RenewFacilityLicenseCommand, FacilityResponse>
{
    /// <inheritdoc />
    public async Task<FacilityResponse> Handle(
        RenewFacilityLicenseCommand request,
        CancellationToken cancellationToken)
    {
        var response = await facilityService.RenewLicenseAsync(
            request.FacilityId,
            request.LicenseNumber,
            cancellationToken);

        return response;
    }
}