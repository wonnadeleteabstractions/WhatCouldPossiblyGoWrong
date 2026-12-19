using WhatCouldPossiblyGoWrong.PrescriptionService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Entities;

/// <summary>
///     Represents a single dispensing of a prescribed medication by a pharmacy.
/// </summary>
public sealed class Dispense
{
    /// <summary>Unique identifier of the dispense.</summary>
    public DispenseId Id { get; }

    /// <summary>Identifier of the pharmacy that dispensed the medication.</summary>
    public PharmacyId PharmacyId { get; }

    /// <summary>Identifier of the pharmacist who dispensed the medication.</summary>
    public PharmacistId PharmacistId { get; }

    /// <summary>Identifier of the dispensed medicinal product (trade package).</summary>
    public ProductId ProductId { get; }

    /// <summary>Trade name of the dispensed product at the time of dispensing.</summary>
    public TradeName ProductTradeName { get; }

    /// <summary>Number of packages dispensed.</summary>
    public Quantity Quantity { get; }

    /// <summary>Date and time when the medication was dispensed (UTC).</summary>
    public UtcTimestamp DispensedAt { get; }

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private Dispense()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private Dispense(
        DispenseId id,
        PharmacyId pharmacyId,
        PharmacistId pharmacistId,
        ProductId productId,
        TradeName productTradeName,
        Quantity quantity,
        UtcTimestamp dispensedAt)
    {
        Id = id;
        PharmacyId = pharmacyId;
        PharmacistId = pharmacistId;
        ProductId = productId;
        ProductTradeName = productTradeName;
        Quantity = quantity;
        DispensedAt = dispensedAt;
    }

    /// <summary>
    ///     Creates a new dispense record.
    /// </summary>
    internal static Dispense Create(
        DispenseId id,
        PharmacyId pharmacyId,
        PharmacistId pharmacistId,
        ProductId productId,
        TradeName productTradeName,
        Quantity quantity,
        UtcTimestamp dispensedAt) =>
        new(id, pharmacyId, pharmacistId, productId, productTradeName, quantity, dispensedAt);
}