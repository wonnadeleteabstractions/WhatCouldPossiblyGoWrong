namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Enums;

/// <summary>
///     Lifecycle status of a prescription.
/// </summary>
public enum PrescriptionStatus
{
    Active,
    PartiallyDispensed,
    Dispensed,
    Revoked
}