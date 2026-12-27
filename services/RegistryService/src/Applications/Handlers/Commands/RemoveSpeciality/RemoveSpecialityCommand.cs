using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RemoveSpeciality;

/// <summary>
///     Command to remove a medical speciality from a practitioner.
/// </summary>
public sealed record RemoveSpecialityCommand(
    Guid PractitionerId,
    string Speciality) : ICommand<PractitionerResponse>;