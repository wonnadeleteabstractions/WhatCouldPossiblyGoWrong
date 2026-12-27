using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.AddSpeciality;

/// <summary>
///     Command to add a medical speciality to a doctor.
/// </summary>
public sealed record AddSpecialityCommand(
    Guid PractitionerId,
    string Speciality) : ICommand<PractitionerResponse>;