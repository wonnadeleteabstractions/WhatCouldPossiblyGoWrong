using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenameFacility;

/// <summary>
///     Command to change the official name of a facility.
/// </summary>
public sealed record RenameFacilityCommand(
    Guid FacilityId,
    string Name) : ICommand<FacilityResponse>;