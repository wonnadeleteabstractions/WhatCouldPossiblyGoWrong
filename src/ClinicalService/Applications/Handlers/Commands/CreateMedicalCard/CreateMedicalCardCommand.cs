using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.CreateMedicalCard;

/// <summary>
///     Command to open a medical card for the patient.
/// </summary>
public sealed record CreateMedicalCardCommand(
    Guid PatientId) : ICommand<MedicalCardResponse>;