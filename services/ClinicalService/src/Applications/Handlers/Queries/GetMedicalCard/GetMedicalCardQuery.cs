using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetMedicalCard;

/// <summary>
///     Query to get a patient's medical card.
/// </summary>
public sealed record GetMedicalCardQuery(
    Guid PatientId,
    Guid RequesterId) : IQuery<MedicalCardResponse>;