using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.AssignPractitionerRole;

/// <summary>
///     Command to give a user the role of their registered profession (Doctor, Nurse or Pharmacist).
/// </summary>
public sealed record AssignPractitionerRoleCommand(
    Guid UserId,
    UserRole Role) : ICommand<UserResponse>;