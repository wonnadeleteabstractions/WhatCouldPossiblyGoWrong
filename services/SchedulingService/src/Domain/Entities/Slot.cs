using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Enums;
using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.SchedulingService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.Entities;

/// <summary>
///     Represents a bookable time slot within a doctor's working day.
/// </summary>
public sealed class Slot
{
    /// <summary>Unique identifier of the slot.</summary>
    public SlotId Id { get; }

    /// <summary>Time interval of the slot in the facility's local time.</summary>
    public TimeRange Time { get; }

    /// <summary>Current availability of the slot.</summary>
    public SlotStatus Status { get; private set; }

    /// <summary>Identifier of the appointment that took the slot.</summary>
    public AppointmentId? AppointmentId { get; private set; }

    /// <summary>Reason the slot was blocked.</summary>
    public BlockReason? BlockReason { get; private set; }

    /// <summary>Indicates whether the slot can be booked.</summary>
    public bool IsAvailable => Status is SlotStatus.Available;

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Slot()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Slot(SlotId id, TimeRange time)
    {
        Id = id;
        Time = time;
        Status = SlotStatus.Available;
    }

    /// <summary>
    ///     Creates a new available slot.
    /// </summary>
    internal static Slot Create(SlotId id, TimeRange time) => new(id, time);

    /// <summary>
    ///     Takes the slot for an appointment.
    /// </summary>
    internal void Reserve(AppointmentId appointmentId)
    {
        if (Status is SlotStatus.Booked && AppointmentId == appointmentId)
        {
            return;
        }

        if (!IsAvailable)
        {
            throw new SchedulingException($"The {Time} slot is not available for booking.");
        }

        AppointmentId = appointmentId;
        Status = SlotStatus.Booked;
    }

    /// <summary>
    ///     Frees the slot taken by the specified appointment.
    /// </summary>
    internal void Release(AppointmentId appointmentId)
    {
        if (Status is not SlotStatus.Booked || AppointmentId != appointmentId)
        {
            throw new SchedulingException($"The {Time} slot is not booked by this appointment.");
        }

        AppointmentId = null;
        Status = SlotStatus.Available;
    }

    /// <summary>
    ///     Closes an available slot for booking.
    /// </summary>
    internal void Block(BlockReason reason)
    {
        if (Status is SlotStatus.Booked)
        {
            throw new SchedulingException(
                $"The {Time} slot is booked; cancel the appointment before blocking the slot.");
        }

        BlockReason = reason;
        Status = SlotStatus.Blocked;
    }

    /// <summary>
    ///     Opens a blocked slot for booking again.
    /// </summary>
    internal void Unblock()
    {
        if (Status is not SlotStatus.Blocked)
        {
            return;
        }

        BlockReason = null;
        Status = SlotStatus.Available;
    }
}