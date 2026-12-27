using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.DeactivatePractitioner;

/// <summary>
///     Command to deactivate a practitioner and end their ongoing employments.
/// </summary>
public sealed record DeactivatePractitionerCommand(
    Guid PractitionerId,
    DateOnly? EndsOn) : ICommand<PractitionerResponse>;