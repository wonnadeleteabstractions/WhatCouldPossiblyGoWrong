using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetPatientEncounters;

/// <summary>
///     Handles <see cref="GetPatientEncountersQuery"/>.
/// </summary>
public sealed class GetPatientEncountersQueryHandler(
    IEncounterService encounterService,
    TimeProvider timeProvider) : IQueryHandler<GetPatientEncountersQuery, PagedResponse<EncounterResponse>>
{
    /// <inheritdoc />
    public async Task<PagedResponse<EncounterResponse>> Handle(
        GetPatientEncountersQuery request,
        CancellationToken cancellationToken)
    {
        return await encounterService.GetPatientEncountersAsync(
            request.PatientId,
            request.RequesterId,
            request.PageNumber,
            request.PageSize,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}