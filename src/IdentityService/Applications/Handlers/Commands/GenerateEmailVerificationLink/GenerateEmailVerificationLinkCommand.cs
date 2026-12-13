using WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Handlers.Commands.GenerateEmailVerificationLink;

/// <summary>
///     Command to generate an email verification link for a user.
/// </summary>
public sealed record GenerateEmailVerificationLinkCommand(
    Guid UserId) : ICommand<EmailVerificationResponse>;