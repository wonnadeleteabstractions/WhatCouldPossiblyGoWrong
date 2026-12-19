using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.GrantAccess;

/// <summary>
///     Command to grant a doctor access to the patient's medical card.
/// </summary>
public sealed record GrantAccessCommand(
    Guid PatientId,
    Guid DoctorId,
    DateTimeOffset ExpiresAt) : ICommand<AccessGrantResponse>;