using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ActivatePractitioner;

/// <summary>
///     Command to allow a deactivated practitioner to work again.
/// </summary>
public sealed record ActivatePractitionerCommand(
    Guid PractitionerId) : ICommand<PractitionerResponse>;