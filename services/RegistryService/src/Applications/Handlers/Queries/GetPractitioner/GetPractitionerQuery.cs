using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetPractitioner;

/// <summary>
///     Query to get a practitioner.
/// </summary>
public sealed record GetPractitionerQuery(
    Guid PractitionerId) : IQuery<PractitionerResponse>;