using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenewPractitionerLicense;

/// <summary>
///     Handles <see cref="RenewPractitionerLicenseCommand"/>.
/// </summary>
public sealed class RenewPractitionerLicenseCommandHandler(
    IPractitionerService practitionerService) : ICommandHandler<RenewPractitionerLicenseCommand, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        RenewPractitionerLicenseCommand request,
        CancellationToken cancellationToken)
    {
        var response = await practitionerService.RenewLicenseAsync(
            request.PractitionerId,
            request.LicenseNumber,
            cancellationToken);

        return response;
    }
}