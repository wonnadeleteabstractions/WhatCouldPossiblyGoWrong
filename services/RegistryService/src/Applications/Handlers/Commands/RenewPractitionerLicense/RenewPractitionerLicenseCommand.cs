using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenewPractitionerLicense;

/// <summary>
///     Command to replace the professional license of a practitioner.
/// </summary>
public sealed record RenewPractitionerLicenseCommand(
    Guid PractitionerId,
    string LicenseNumber) : ICommand<PractitionerResponse>;