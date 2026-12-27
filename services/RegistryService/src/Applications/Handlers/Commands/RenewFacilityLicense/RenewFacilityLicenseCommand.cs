using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenewFacilityLicense;

/// <summary>
///     Command to replace the license a facility operates under.
/// </summary>
public sealed record RenewFacilityLicenseCommand(
    Guid FacilityId,
    string LicenseNumber) : ICommand<FacilityResponse>;