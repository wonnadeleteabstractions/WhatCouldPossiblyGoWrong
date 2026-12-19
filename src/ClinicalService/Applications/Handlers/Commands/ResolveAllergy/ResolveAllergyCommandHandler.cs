using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ResolveAllergy;

/// <summary>
///     Handles <see cref="ResolveAllergyCommand"/>.
/// </summary>
public sealed class ResolveAllergyCommandHandler(
    IMedicalCardService medicalCardService,
    TimeProvider timeProvider) : ICommandHandler<ResolveAllergyCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        ResolveAllergyCommand request,
        CancellationToken cancellationToken)
    {
        await medicalCardService.ResolveAllergyAsync(
            request.PatientId,
            request.DoctorId,
            request.AllergyId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}