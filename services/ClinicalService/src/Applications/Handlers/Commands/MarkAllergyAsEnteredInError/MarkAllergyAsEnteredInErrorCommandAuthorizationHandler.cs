using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkAllergyAsEnteredInError;

/// <summary>
///     Authorizes <see cref="MarkAllergyAsEnteredInErrorCommand"/>.
/// </summary>
public sealed class MarkAllergyAsEnteredInErrorCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<MarkAllergyAsEnteredInErrorCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(MarkAllergyAsEnteredInErrorCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(MarkAllergyAsEnteredInErrorCommand), UserRoleTypes.Doctor);
        return Task.CompletedTask;
    }
}
