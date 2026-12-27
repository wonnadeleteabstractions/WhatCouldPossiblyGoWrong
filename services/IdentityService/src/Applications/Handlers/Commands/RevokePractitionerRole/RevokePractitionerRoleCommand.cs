using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.RevokePractitionerRole;

/// <summary>
///     Command to turn a deactivated practitioner back into a patient.
/// </summary>
public sealed record RevokePractitionerRoleCommand(
    Guid UserId) : ICommand<UserResponse>;