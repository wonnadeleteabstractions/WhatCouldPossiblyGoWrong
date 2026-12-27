using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.SuspendFacility;

/// <summary>
///     Command to temporarily stop a facility from operating.
/// </summary>
public sealed record SuspendFacilityCommand(
    Guid FacilityId) : ICommand<FacilityResponse>;