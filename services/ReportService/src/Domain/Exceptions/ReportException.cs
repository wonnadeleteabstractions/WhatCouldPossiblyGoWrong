using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ReportService.Domain.Exceptions;

/// <summary>
///     Thrown when a report domain invariant or business rule is violated.
/// </summary>
public sealed class ReportException(string message)
    : DomainException(message);