using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.ChangeEmail;

/// <summary>
///     Command to change a user's email address.
/// </summary>
public sealed record ChangeEmailCommand(
    Guid UserId,
    string NewEmail) : ICommand<UserVerificationResponse>;