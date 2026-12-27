using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ResumeFacility;

/// <summary>
///     Command to resume operation of a suspended facility.
/// </summary>
public sealed record ResumeFacilityCommand(
    Guid FacilityId) : ICommand<FacilityResponse>;