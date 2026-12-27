using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenamePractitioner;

/// <summary>
///     Command to change the name of a practitioner.
/// </summary>
public sealed record RenamePractitionerCommand(
    Guid PractitionerId,
    string FirstName,
    string LastName) : ICommand<PractitionerResponse>;