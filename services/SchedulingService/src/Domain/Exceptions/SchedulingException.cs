using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.SchedulingService.Domain.Exceptions;

/// <summary>
///     Thrown when a scheduling domain invariant or business rule is violated.
/// </summary>
public sealed class SchedulingException(string message)
    : DomainException(message);