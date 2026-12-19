using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkVaccinationAsEnteredInError;

/// <summary>
///     Handles <see cref="MarkVaccinationAsEnteredInErrorCommand"/>.
/// </summary>
public sealed class MarkVaccinationAsEnteredInErrorCommandHandler(
    IMedicalCardService medicalCardService,
    TimeProvider timeProvider) : ICommandHandler<MarkVaccinationAsEnteredInErrorCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        MarkVaccinationAsEnteredInErrorCommand request,
        CancellationToken cancellationToken)
    {
        await medicalCardService.MarkVaccinationAsEnteredInErrorAsync(
            request.PatientId,
            request.PractitionerId,
            request.VaccinationId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}