using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkAllergyAsEnteredInError;

/// <summary>
///     Handles <see cref="MarkAllergyAsEnteredInErrorCommand"/>.
/// </summary>
public sealed class MarkAllergyAsEnteredInErrorCommandHandler(
    IMedicalCardService medicalCardService,
    TimeProvider timeProvider) : ICommandHandler<MarkAllergyAsEnteredInErrorCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        MarkAllergyAsEnteredInErrorCommand request,
        CancellationToken cancellationToken)
    {
        await medicalCardService.MarkAllergyAsEnteredInErrorAsync(
            request.PatientId,
            request.DoctorId,
            request.AllergyId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}