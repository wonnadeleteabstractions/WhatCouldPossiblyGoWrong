using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Domain.Exceptions;

/// <summary>
///     Thrown when a clinical domain invariant or business rule is violated.
/// </summary>
public sealed class ClinicalException(string message)
    : DomainException(message);