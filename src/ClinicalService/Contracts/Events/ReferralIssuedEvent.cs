using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;

/// <summary>
///     Published after a doctor issues a referral to a specialist.
/// </summary>
public sealed record ReferralIssuedEvent(
    Guid PatientId,
    Guid ReferralId,
    string Speciality,
    DateTimeOffset ValidUntil,
    DateTimeOffset IssuedAt) : EventBase(IssuedAt);