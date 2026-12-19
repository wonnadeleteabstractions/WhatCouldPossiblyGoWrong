using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;

/// <summary>
///     Represents a time-limited permission for a doctor to access a patient's medical card.
/// </summary>
public sealed class AccessGrant
{
    /// <summary>Unique identifier of the access grant.</summary>
    public AccessGrantId Id { get; }

    /// <summary>Identifier of the doctor who is granted access.</summary>
    public DoctorId DoctorId { get; }

    /// <summary>Legal basis of the access.</summary>
    public AccessBasis Basis { get; }

    /// <summary>Justification of the access; mandatory for emergency access.</summary>
    public AccessGrantReason? Reason { get; }

    /// <summary>Date and time from which the access is effective (UTC).</summary>
    public UtcTimestamp GrantedAt { get; }

    /// <summary>Date and time when the access expires (UTC).</summary>
    public UtcTimestamp ExpiresAt { get; }

    /// <summary>Date and time when the access was revoked before expiry (UTC).</summary>
    public UtcTimestamp? RevokedAt { get; private set; }

    /// <summary>Date and time when the record was created (UTC).</summary>
    public UtcTimestamp CreatedAt { get; }

    /// <summary>Indicates whether the access was revoked.</summary>
    public bool IsRevoked => RevokedAt.HasValue;

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private AccessGrant()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private AccessGrant(
        AccessGrantId id,
        DoctorId doctorId,
        AccessBasis basis,
        AccessGrantReason? reason,
        UtcTimestamp grantedAt,
        UtcTimestamp expiresAt,
        UtcTimestamp createdAt)
    {
        if (!Enum.IsDefined(basis))
        {
            throw new ClinicalException("The specified access basis is invalid.");
        }

        if (basis is AccessBasis.Emergency && !reason.HasValue)
        {
            throw new ClinicalException("A reason is required to grant emergency access.");
        }

        if (expiresAt <= grantedAt)
        {
            throw new ClinicalException("Access must expire after the time it was granted.");
        }

        Id = id;
        DoctorId = doctorId;
        Basis = basis;
        Reason = reason;
        GrantedAt = grantedAt;
        ExpiresAt = expiresAt;
        CreatedAt = createdAt;
    }

    /// <summary>
    ///     Creates a new access grant.
    /// </summary>
    internal static AccessGrant Create(
        AccessGrantId id,
        DoctorId doctorId,
        AccessBasis basis,
        AccessGrantReason? reason,
        UtcTimestamp grantedAt,
        UtcTimestamp expiresAt,
        UtcTimestamp createdAt) =>
        new(id, doctorId, basis, reason, grantedAt, expiresAt, createdAt);

    /// <summary>
    ///     Checks whether the access is effective at the specified UTC time.
    /// </summary>
    public bool IsActive(UtcTimestamp now) =>
        !IsRevoked && now >= GrantedAt && now < ExpiresAt;

    /// <summary>
    ///     Revokes the access before it expires.
    /// </summary>
    internal void Revoke(UtcTimestamp revokedAt)
    {
        if (IsRevoked)
        {
            return;
        }

        if (revokedAt < GrantedAt)
        {
            throw new ClinicalException(
                "The revocation time cannot be earlier than the time the access was granted.");
        }

        RevokedAt = revokedAt;
    }
}