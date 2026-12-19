using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RevokeAccess;

/// <summary>
///     Command to revoke an access grant to the patient's medical card.
/// </summary>
public sealed record RevokeAccessCommand(
    Guid PatientId,
    Guid AccessGrantId) : ICommand<AccessGrantResponse>;