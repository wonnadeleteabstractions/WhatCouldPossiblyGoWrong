using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Contracts;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;

/// <summary>
///     Published after a doctor cancels an unused referral.
/// </summary>
public sealed record ReferralCancelledEvent(
    Guid PatientId,
    Guid ReferralId,
    string Speciality,
    DateTimeOffset CancelledAt) : EventBase(CancelledAt);