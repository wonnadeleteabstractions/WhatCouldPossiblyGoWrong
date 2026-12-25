using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.CancelReferral;

/// <summary>
///     Authorizes <see cref="CancelReferralCommand"/>.
/// </summary>
public sealed class CancelReferralCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<CancelReferralCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(CancelReferralCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(CancelReferralCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
