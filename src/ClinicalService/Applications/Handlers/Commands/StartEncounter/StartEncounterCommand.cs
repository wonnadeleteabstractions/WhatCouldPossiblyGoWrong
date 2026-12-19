using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.StartEncounter;

/// <summary>
///     Command to start an encounter with a referral.
/// </summary>
public sealed record StartEncounterCommand(
    Guid PatientId,
    Guid DoctorId,
    Guid FacilityId,
    Guid ReferralId) : ICommand<EncounterResponse>;