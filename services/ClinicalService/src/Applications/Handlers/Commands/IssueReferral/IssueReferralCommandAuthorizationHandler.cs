using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.IssueReferral;

/// <summary>
///     Authorizes <see cref="IssueReferralCommand"/>.
/// </summary>
public sealed class IssueReferralCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<IssueReferralCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(IssueReferralCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(IssueReferralCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
