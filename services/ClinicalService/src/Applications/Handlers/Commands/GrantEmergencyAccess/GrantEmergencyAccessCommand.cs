using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.GrantEmergencyAccess;

/// <summary>
///     Command to take emergency access to a patient's medical card.
/// </summary>
public sealed record GrantEmergencyAccessCommand(
    Guid PatientId,
    Guid DoctorId,
    string Reason) : ICommand<AccessGrantResponse>;