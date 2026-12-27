using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.EmployPractitioner;

/// <summary>
///     Command to employ a practitioner at a facility.
/// </summary>
public sealed record EmployPractitionerCommand(
    Guid PractitionerId,
    Guid FacilityId,
    string JobTitle,
    DateOnly StartsOn) : ICommand<PractitionerResponse>;