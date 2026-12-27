using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.CloseFacility;

/// <summary>
///     Command to permanently close a facility.
/// </summary>
public sealed record CloseFacilityCommand(
    Guid FacilityId) : ICommand<FacilityResponse>;