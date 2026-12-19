using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetEncounter;

/// <summary>
///     Query to get an encounter.
/// </summary>
public sealed record GetEncounterQuery(
    Guid EncounterId,
    Guid RequesterId) : IQuery<EncounterResponse>;