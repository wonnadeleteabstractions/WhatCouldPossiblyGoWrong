using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.ReactivateAllergy;

/// <summary>
///     Handles <see cref="ReactivateAllergyCommand"/>.
/// </summary>
public sealed class ReactivateAllergyCommandHandler(
    IMedicalCardService medicalCardService,
    TimeProvider timeProvider) : ICommandHandler<ReactivateAllergyCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        ReactivateAllergyCommand request,
        CancellationToken cancellationToken)
    {
        await medicalCardService.ReactivateAllergyAsync(
            request.PatientId,
            request.DoctorId,
            request.AllergyId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}