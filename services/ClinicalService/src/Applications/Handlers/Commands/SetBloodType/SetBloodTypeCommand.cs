using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.SetBloodType;

/// <summary>
///     Command to record the patient's blood type.
/// </summary>
public sealed record SetBloodTypeCommand(
    Guid PatientId,
    Guid DoctorId,
    string BloodType) : ICommand;