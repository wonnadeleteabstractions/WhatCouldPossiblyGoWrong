using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetMyPractitioner;

/// <summary>
///     Query to get the practitioner profile of the current user.
/// </summary>
public sealed record GetMyPractitionerQuery(
    Guid UserId) : IQuery<PractitionerResponse>;