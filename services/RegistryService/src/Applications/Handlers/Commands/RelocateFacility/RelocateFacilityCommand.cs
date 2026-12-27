using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RelocateFacility;

/// <summary>
///     Command to move a facility to a new address.
/// </summary>
public sealed record RelocateFacilityCommand(
    Guid FacilityId,
    AddressRequest Address) : ICommand<FacilityResponse>;