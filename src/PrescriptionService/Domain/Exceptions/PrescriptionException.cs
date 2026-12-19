using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.PrescriptionService.Domain.Exceptions;

/// <summary>
///     Thrown when a prescription domain invariant or business rule is violated.
/// </summary>
public sealed class PrescriptionException(string message)
    : DomainException(message);