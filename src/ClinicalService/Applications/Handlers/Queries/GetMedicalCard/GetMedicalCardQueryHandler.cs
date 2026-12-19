using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetMedicalCard;

/// <summary>
///     Handles <see cref="GetMedicalCardQuery"/>.
/// </summary>
public sealed class GetMedicalCardQueryHandler(
    IMedicalCardService medicalCardService,
    TimeProvider timeProvider) : IQueryHandler<GetMedicalCardQuery, MedicalCardResponse>
{
    /// <inheritdoc />
    public async Task<MedicalCardResponse> Handle(
        GetMedicalCardQuery request,
        CancellationToken cancellationToken)
    {
        return await medicalCardService.GetAsync(
            request.PatientId,
            request.RequesterId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}