using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Enums;
using WhatCouldPossiblyGoWrong.SchedulingService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.SchedulingService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.Aggregates;

/// <summary>
///     Represents an appointment aggregate.
/// </summary>
public sealed class Appointment
{
    /// <summary>Unique identifier of the appointment.</summary>
    public AppointmentId Id { get; }

    /// <summary>Identifier of the patient who booked the appointment.</summary>
    public PatientId PatientId { get; }

    /// <summary>Identifier of the doctor the patient is booked with.</summary>
    public DoctorId DoctorId { get; private set; }

    /// <summary>Identifier of the facility where the visit takes place.</summary>
    public FacilityId FacilityId { get; private set; }

    /// <summary>Identifier of the schedule the slot belongs to.</summary>
    public ScheduleId ScheduleId { get; private set; }

    /// <summary>Identifier of the booked slot.</summary>
    public SlotId SlotId { get; private set; }

    /// <summary>Day of the visit.</summary>
    public DateOnly Date { get; private set; }

    /// <summary>Time of the visit in the facility's local time.</summary>
    public TimeRange Time { get; private set; }

    /// <summary>Identifier of the referral the appointment is booked with, if any.</summary>
    public ReferralId? ReferralId { get; }

    /// <summary>Reason for the visit, as described by the patient.</summary>
    public VisitReason? Reason { get; }

    /// <summary>Current lifecycle status of the appointment.</summary>
    public AppointmentStatus Status { get; private set; }

    /// <summary>Date and time when the appointment was booked (UTC).</summary>
    public UtcTimestamp BookedAt { get; }

    /// <summary>Date and time when the appointment was cancelled (UTC).</summary>
    public UtcTimestamp? CancelledAt { get; private set; }

    /// <summary>Party that cancelled the appointment.</summary>
    public CancellationInitiator? CancelledBy { get; private set; }

    /// <summary>Reason the appointment was cancelled.</summary>
    public CancellationReason? CancellationReason { get; private set; }

    /// <summary>Identifier of the encounter the visit resulted in.</summary>
    public EncounterId? EncounterId { get; private set; }

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Appointment()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Appointment(
        AppointmentId id,
        PatientId patientId,
        ReferralId? referralId,
        VisitReason? reason,
        UtcTimestamp bookedAt)
    {
        Id = id;
        PatientId = patientId;
        ReferralId = referralId;
        Reason = reason;
        BookedAt = bookedAt;
        Status = AppointmentStatus.Booked;
    }

    /// <summary>
    ///     Books a slot of the schedule for the patient.
    /// </summary>
    public static Appointment Book(
        Guid id,
        Guid patientId,
        Schedule schedule,
        Guid slotId,
        DateTimeOffset bookedAt,
        Guid? referralId = null,
        string? reason = null)
    {
        ArgumentNullException.ThrowIfNull(schedule);

        var appointment = new Appointment(
            AppointmentId.Of(id),
            PatientId.Of(patientId),
            referralId.HasValue ? ValueObjects.ReferralId.Of(referralId.Value) : null,
            string.IsNullOrWhiteSpace(reason) ? null : VisitReason.Of(reason),
            UtcTimestamp.Of(bookedAt));

        appointment.TakeSlot(schedule, SlotId.Of(slotId));

        return appointment;
    }

    /// <summary>
    ///     Moves the appointment to another slot, possibly in another schedule.
    /// </summary>
    public void Reschedule(Schedule currentSchedule, Schedule newSchedule, Guid newSlotId)
    {
        ArgumentNullException.ThrowIfNull(newSchedule);

        EnsureBooked("rescheduled");
        EnsureOwnSchedule(currentSchedule);

        var slotId = SlotId.Of(newSlotId);

        if (newSchedule.Id == ScheduleId && slotId == SlotId)
        {
            return;
        }

        var previousSlotId = SlotId;

        TakeSlot(newSchedule, slotId);
        currentSchedule.ReleaseSlot(previousSlotId, Id);
    }

    /// <summary>
    ///     Cancels the appointment and frees its slot.
    ///     A reason is required when the facility cancels.
    /// </summary>
    public void Cancel(
        Schedule schedule,
        CancellationInitiator cancelledBy,
        DateTimeOffset cancelledAt,
        string? reason = null)
    {
        if (Status is AppointmentStatus.Cancelled)
        {
            return;
        }

        EnsureBooked("cancelled");
        EnsureOwnSchedule(schedule);

        if (!Enum.IsDefined(cancelledBy))
        {
            throw new SchedulingException("The specified cancellation initiator is invalid.");
        }

        if (cancelledBy is CancellationInitiator.Facility && string.IsNullOrWhiteSpace(reason))
        {
            throw new SchedulingException("A reason is required when the facility cancels an appointment.");
        }

        var timestamp = UtcTimestamp.Of(cancelledAt);

        if (timestamp < BookedAt)
        {
            throw new SchedulingException(
                "The cancellation time cannot be earlier than the time the appointment was booked.");
        }

        schedule.ReleaseSlot(SlotId, Id);

        CancelledAt = timestamp;
        CancelledBy = cancelledBy;
        CancellationReason = string.IsNullOrWhiteSpace(reason) ? null : ValueObjects.CancellationReason.Of(reason);
        Status = AppointmentStatus.Cancelled;
    }

    /// <summary>
    ///     Marks the visit as completed and links the encounter it resulted in.
    /// </summary>
    public void Complete(Guid encounterId)
    {
        var encounter = ValueObjects.EncounterId.Of(encounterId);

        if (Status is AppointmentStatus.Completed && EncounterId == encounter)
        {
            return;
        }

        EnsureBooked("completed");

        EncounterId = encounter;
        Status = AppointmentStatus.Completed;
    }

    /// <summary>
    ///     Records that the patient did not come to the visit. The slot stays taken.
    /// </summary>
    public void MarkAsNoShow()
    {
        if (Status is AppointmentStatus.NoShow)
        {
            return;
        }

        EnsureBooked("marked as a no-show");
        Status = AppointmentStatus.NoShow;
    }

    private void TakeSlot(Schedule schedule, SlotId slotId)
    {
        var slot = schedule.ReserveSlot(slotId, Id);

        ScheduleId = schedule.Id;
        DoctorId = schedule.DoctorId;
        FacilityId = schedule.FacilityId;
        SlotId = slot.Id;
        Date = schedule.Date;
        Time = slot.Time;
    }

    private void EnsureOwnSchedule(Schedule schedule)
    {
        ArgumentNullException.ThrowIfNull(schedule);

        if (schedule.Id != ScheduleId)
        {
            throw new SchedulingException("The schedule does not contain this appointment.");
        }
    }

    private void EnsureBooked(string action)
    {
        if (Status is not AppointmentStatus.Booked)
        {
            throw new SchedulingException(
                $"This appointment is {Status.ToString().ToLowerInvariant()} and cannot be {action}.");
        }
    }
}