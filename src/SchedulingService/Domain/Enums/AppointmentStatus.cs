namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.Enums;

/// <summary>
///     Lifecycle status of an appointment.
/// </summary>
public enum AppointmentStatus
{
    Booked,
    Completed,
    Cancelled,
    NoShow
}