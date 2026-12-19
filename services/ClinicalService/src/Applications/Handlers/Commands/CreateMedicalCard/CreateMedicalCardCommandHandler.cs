using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.CreateMedicalCard;

/// <summary>
///     Handles <see cref="CreateMedicalCardCommand"/>.
/// </summary>
public sealed class CreateMedicalCardCommandHandler(
    IMedicalCardService medicalCardService,
    TimeProvider timeProvider) : ICommandHandler<CreateMedicalCardCommand, MedicalCardResponse>
{
    /// <inheritdoc />
    public async Task<MedicalCardResponse> Handle(
        CreateMedicalCardCommand request,
        CancellationToken cancellationToken)
    {
        return await medicalCardService.CreateAsync(
            request.PatientId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}