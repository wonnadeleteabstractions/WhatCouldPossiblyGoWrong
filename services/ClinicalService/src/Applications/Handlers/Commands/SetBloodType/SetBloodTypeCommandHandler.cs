using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.SetBloodType;

/// <summary>
///     Handles <see cref="SetBloodTypeCommand"/>.
/// </summary>
public sealed class SetBloodTypeCommandHandler(
    IMedicalCardService medicalCardService,
    TimeProvider timeProvider) : ICommandHandler<SetBloodTypeCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        SetBloodTypeCommand request,
        CancellationToken cancellationToken)
    {
        await medicalCardService.SetBloodTypeAsync(
            request.PatientId,
            request.DoctorId,
            Enum.Parse<BloodType>(request.BloodType, ignoreCase: true),
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}