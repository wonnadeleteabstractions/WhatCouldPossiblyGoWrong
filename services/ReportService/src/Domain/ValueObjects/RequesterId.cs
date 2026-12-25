using WhatCouldPossiblyGoWrong.ReportService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ReportService.Domain.ValueObjects;

/// <summary>
///     Value Object representing the ID of the user who requested an operation.
/// </summary>
public readonly record struct RequesterId : IValueObject<Guid>
{
    /// <summary>Value.</summary>
    public Guid Value { get; }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private RequesterId(Guid value) => Value = value;

    /// <summary>
    ///     Wraps the provided value into a Value Object.
    /// </summary>
    public static RequesterId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ReportException("Requester ID cannot be empty.");
        }

        return new(value);
    }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}