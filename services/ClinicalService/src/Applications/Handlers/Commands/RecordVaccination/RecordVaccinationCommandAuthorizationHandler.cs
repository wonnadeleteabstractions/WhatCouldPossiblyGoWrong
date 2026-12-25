using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordVaccination;

/// <summary>
///     Authorizes <see cref="RecordVaccinationCommand"/>.
/// </summary>
public sealed class RecordVaccinationCommandAuthorizationHandler(ICurrentUserSession currentUser)
    : BaseRoleAuthorizationHandler<RecordVaccinationCommand>(currentUser)
{
    /// <inheritdoc />
    public override Task AuthorizeAsync(RecordVaccinationCommand request, CancellationToken cancellationToken)
    {
        RequireRole(nameof(RecordVaccinationCommand), UserRoleTypes.Doctor, UserRoleTypes.Nurse);
        return Task.CompletedTask;
    }
}
