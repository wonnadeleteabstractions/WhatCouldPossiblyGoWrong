using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetEncounter;

/// <summary>
///     Handles <see cref="GetEncounterQuery"/>.
/// </summary>
public sealed class GetEncounterQueryHandler(
    IEncounterService encounterService,
    TimeProvider timeProvider) : IQueryHandler<GetEncounterQuery, EncounterResponse>
{
    /// <inheritdoc />
    public async Task<EncounterResponse> Handle(
        GetEncounterQuery request,
        CancellationToken cancellationToken)
    {
        return await encounterService.GetAsync(
            request.EncounterId,
            request.RequesterId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}