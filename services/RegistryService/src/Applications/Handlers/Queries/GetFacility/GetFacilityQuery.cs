using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetFacility;

/// <summary>
///     Query to get a facility.
/// </summary>
public sealed record GetFacilityQuery(
    Guid FacilityId) : IQuery<FacilityResponse>;