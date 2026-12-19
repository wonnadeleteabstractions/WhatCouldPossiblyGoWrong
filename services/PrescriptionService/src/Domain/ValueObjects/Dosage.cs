using System.Globalization;
using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

/// <summary>
///     Value Object representing a dosage regimen.
/// </summary>
public sealed record Dosage : IValueObject
{
    public const decimal MaxAmountPerIntake = 1000m;
    public const int MaxAmountDecimalPlaces = 3;
    public const int MinIntakesPerDay = 1;
    public const int MaxIntakesPerDay = 24;
    public const int MinDurationDays = 1;
    public const int MaxDurationDays = 365;

    /// <summary>Amount taken per intake, e.g. 1 or 0.5.</summary>
    public decimal AmountPerIntake { get; }

    /// <summary>Unit the amount is measured in, e.g. 'tablet' or 'ml'.</summary>
    public DosageUnit Unit { get; }

    /// <summary>Number of intakes per day.</summary>
    public int IntakesPerDay { get; }

    /// <summary>Duration of the course in days.</summary>
    public int DurationDays { get; }

    /// <summary>Additional intake instructions, e.g. 'after meals'.</summary>
    public DosageInstructions? Instructions { get; }

    /// <summary>Total amount needed for the whole course, measured in <see cref="Unit"/>.</summary>
    public decimal TotalAmount => AmountPerIntake * IntakesPerDay * DurationDays;

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Dosage(
        decimal amountPerIntake,
        DosageUnit unit,
        int intakesPerDay,
        int durationDays,
        DosageInstructions? instructions)
    {
        AmountPerIntake = amountPerIntake;
        Unit = unit;
        IntakesPerDay = intakesPerDay;
        DurationDays = durationDays;
        Instructions = instructions;
    }

    /// <summary>
    ///     Wraps the provided values into a Value Object.
    /// </summary>
    public static Dosage Of(
        decimal amountPerIntake,
        string unit,
        int intakesPerDay,
        int durationDays,
        string? instructions = null)
    {
        if (amountPerIntake is <= 0 or > MaxAmountPerIntake)
        {
            throw new PrescriptionException(
                $"Amount per intake must be greater than 0 and not exceed {MaxAmountPerIntake}.");
        }

        if (decimal.Round(amountPerIntake, MaxAmountDecimalPlaces) != amountPerIntake)
        {
            throw new PrescriptionException(
                $"Amount per intake cannot have more than {MaxAmountDecimalPlaces} decimal places.");
        }

        if (intakesPerDay is < MinIntakesPerDay or > MaxIntakesPerDay)
        {
            throw new PrescriptionException(
                $"Intakes per day must be between {MinIntakesPerDay} and {MaxIntakesPerDay}.");
        }

        if (durationDays is < MinDurationDays or > MaxDurationDays)
        {
            throw new PrescriptionException(
                $"Course duration must be between {MinDurationDays} and {MaxDurationDays} days.");
        }

        return new Dosage(
            amountPerIntake,
            DosageUnit.Of(unit),
            intakesPerDay,
            durationDays,
            string.IsNullOrWhiteSpace(instructions) ? null : DosageInstructions.Of(instructions));
    }

    /// <inheritdoc />
    public override string ToString()
    {
        var amount = AmountPerIntake.ToString("0.###", CultureInfo.InvariantCulture);
        var regimen = $"{amount} {Unit} x{IntakesPerDay}/day for {DurationDays} days";

        return Instructions is { } instructions ? $"{regimen}, {instructions}" : regimen;
    }
}