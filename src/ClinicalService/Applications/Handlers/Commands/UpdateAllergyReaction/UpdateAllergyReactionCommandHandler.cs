using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.UpdateAllergyReaction;

/// <summary>
///     Handles <see cref="UpdateAllergyReactionCommand"/>.
/// </summary>
public sealed class UpdateAllergyReactionCommandHandler(
    IMedicalCardService medicalCardService,
    TimeProvider timeProvider) : ICommandHandler<UpdateAllergyReactionCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        UpdateAllergyReactionCommand request,
        CancellationToken cancellationToken)
    {
        await medicalCardService.UpdateAllergyReactionAsync(
            request.PatientId,
            request.DoctorId,
            request.AllergyId,
            request.Reaction,
            request.IsCritical,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}