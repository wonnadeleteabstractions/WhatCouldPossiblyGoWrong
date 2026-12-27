using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.EndEmployment;

/// <summary>
///     Command to end an ongoing employment on the specified day.
/// </summary>
public sealed record EndEmploymentCommand(
    Guid PractitionerId,
    Guid EmploymentId,
    DateOnly EndsOn) : ICommand<PractitionerResponse>;