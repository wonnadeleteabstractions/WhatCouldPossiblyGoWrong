using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordComplaints;

/// <summary>
///     Command to record the patient's complaints.
/// </summary>
public sealed record RecordComplaintsCommand(
    Guid EncounterId,
    Guid DoctorId,
    string? Value) : ICommand<EncounterResponse>;