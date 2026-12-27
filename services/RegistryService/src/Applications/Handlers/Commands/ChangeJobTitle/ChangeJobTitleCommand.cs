using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ChangeJobTitle;

/// <summary>
///     Command to change the position held in an ongoing employment.
/// </summary>
public sealed record ChangeJobTitleCommand(
    Guid PractitionerId,
    Guid EmploymentId,
    string JobTitle) : ICommand<PractitionerResponse>;