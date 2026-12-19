using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetDoctorEncounters;

/// <summary>
///     Handles <see cref="GetDoctorEncountersQuery"/>.
/// </summary>
public sealed class GetDoctorEncountersQueryHandler(
    IEncounterService encounterService) : IQueryHandler<GetDoctorEncountersQuery, PagedResponse<EncounterResponse>>
{
    /// <inheritdoc />
    public async Task<PagedResponse<EncounterResponse>> Handle(
        GetDoctorEncountersQuery request,
        CancellationToken cancellationToken)
    {
        return await encounterService.GetDoctorEncountersAsync(
            request.DoctorId,
            request.Status,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}