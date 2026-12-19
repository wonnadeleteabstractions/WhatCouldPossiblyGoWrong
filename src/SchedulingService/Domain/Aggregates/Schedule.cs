using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Entities;
using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.SchedulingService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.Aggregates;

/// <summary>
///     Represents a schedule aggregate.
/// </summary>
public sealed class Schedule
{
    /// <summary>Unique identifier of the schedule.</summary>
    public ScheduleId Id { get; }

    /// <summary>Identifier of the doctor who works on this day.</summary>
    public DoctorId DoctorId { get; }

    /// <summary>Identifier of the facility where the doctor works on this day.</summary>
    public FacilityId FacilityId { get; }

    /// <summary>Working day.</summary>
    public DateOnly Date { get; }

    /// <summary>Working hours on this day.</summary>
    public TimeRange WorkingHours { get; }

    /// <summary>Length of a single slot.</summary>
    public SlotDuration SlotDuration { get; }

    private readonly List<Slot> _slots = [];

    /// <summary>Slots the working hours are split into, ordered by time.</summary>
    public IReadOnlyCollection<Slot> Slots => _slots.AsReadOnly();

    /// <summary>Slots that can currently be booked.</summary>
    public IReadOnlyCollection<Slot> AvailableSlots => _slots.Where(s => s.IsAvailable).ToList().AsReadOnly();

    /// <summary>Indicates whether at least one slot is booked.</summary>
    public bool HasBookings => _slots.Exists(s => s.AppointmentId.HasValue);

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Schedule()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Schedule(
        ScheduleId id,
        DoctorId doctorId,
        FacilityId facilityId,
        DateOnly date,
        TimeRange workingHours,
        SlotDuration slotDuration)
    {
        if (date == default)
        {
            throw new SchedulingException("Schedule date cannot be empty.");
        }

        if (workingHours.Duration.Ticks % slotDuration.Value.Ticks != 0)
        {
            throw new SchedulingException(
                $"Working hours {workingHours} cannot be split evenly into {slotDuration} slots.");
        }

        Id = id;
        DoctorId = doctorId;
        FacilityId = facilityId;
        Date = date;
        WorkingHours = workingHours;
        SlotDuration = slotDuration;

        for (var start = workingHours.StartsAt; start < workingHours.EndsAt; start = start.Add(slotDuration.Value))
        {
            _slots.Add(Slot.Create(
                SlotId.Of(Guid.CreateVersion7()),
                TimeRange.Of(start, start.Add(slotDuration.Value))));
        }
    }

    /// <summary>
    ///     Plans a doctor's working day and splits it into slots.
    /// </summary>
    public static Schedule Plan(
        Guid id,
        Guid doctorId,
        Guid facilityId,
        DateOnly date,
        TimeOnly startsAt,
        TimeOnly endsAt,
        int slotDurationMinutes)
    {
        return new Schedule(
            ScheduleId.Of(id),
            DoctorId.Of(doctorId),
            FacilityId.Of(facilityId),
            date,
            TimeRange.Of(startsAt, endsAt),
            SlotDuration.OfMinutes(slotDurationMinutes));
    }

    /// <summary>
    ///     Closes a single slot for booking.
    /// </summary>
    public void BlockSlot(Guid slotId, string reason) =>
        GetSlot(SlotId.Of(slotId)).Block(BlockReason.Of(reason));

    /// <summary>
    ///     Closes all slots that overlap the specified time, e.g. for a lunch break.
    /// </summary>
    public void BlockTime(TimeOnly from, TimeOnly to, string reason)
    {
        var range = TimeRange.Of(from, to);
        var blockReason = BlockReason.Of(reason);
        var affected = _slots.Where(s => s.Time.Overlaps(range)).ToList();

        if (affected.Count == 0)
        {
            throw new SchedulingException($"The time {range} is outside the working hours {WorkingHours}.");
        }

        if (affected.Exists(s => s.AppointmentId.HasValue))
        {
            throw new SchedulingException(
                $"The time {range} contains booked slots; cancel those appointments first.");
        }

        foreach (var slot in affected)
        {
            slot.Block(blockReason);
        }
    }

    /// <summary>
    ///     Opens a blocked slot for booking again.
    /// </summary>
    public void UnblockSlot(Guid slotId) => GetSlot(SlotId.Of(slotId)).Unblock();

    /// <summary>
    ///     Takes a slot for an appointment. Called only by <see cref="Appointment"/>.
    /// </summary>
    internal Slot ReserveSlot(SlotId slotId, AppointmentId appointmentId)
    {
        var slot = GetSlot(slotId);

        slot.Reserve(appointmentId);

        return slot;
    }

    /// <summary>
    ///     Frees a slot taken by an appointment. Called only by <see cref="Appointment"/>.
    /// </summary>
    internal void ReleaseSlot(SlotId slotId, AppointmentId appointmentId) =>
        GetSlot(slotId).Release(appointmentId);

    private Slot GetSlot(SlotId slotId) =>
        _slots.SingleOrDefault(s => s.Id == slotId)
        ?? throw new SchedulingException("The slot was not found in this schedule.");
}