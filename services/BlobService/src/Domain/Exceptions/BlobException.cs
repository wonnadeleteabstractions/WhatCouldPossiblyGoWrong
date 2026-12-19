using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.BlobService.Domain.Exceptions;

/// <summary>
///     Thrown when a blob domain invariant or business rule is violated.
/// </summary>
public sealed class BlobException(string message)
    : DomainException(message);