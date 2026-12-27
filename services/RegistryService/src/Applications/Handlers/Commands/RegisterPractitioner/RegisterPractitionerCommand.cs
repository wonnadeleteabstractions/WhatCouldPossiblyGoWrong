using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RegisterPractitioner;

/// <summary>
///     Command to add a practitioner to the registry.
/// </summary>
public sealed record RegisterPractitionerCommand(
    Guid UserId,
    string FirstName,
    string LastName,
    string Profession,
    string LicenseNumber,
    IReadOnlyCollection<string> Specialities) : ICommand<PractitionerResponse>;