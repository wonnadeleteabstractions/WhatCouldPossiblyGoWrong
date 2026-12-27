using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RegisterFacility;

/// <summary>
///     Command to add a facility to the registry.
/// </summary>
public sealed record RegisterFacilityCommand(
    string Name,
    string Type,
    string LicenseNumber,
    AddressRequest Address,
    string PhoneNumber,
    string? Email) : ICommand<FacilityResponse>;