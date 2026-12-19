using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.IdentityService.Domain.Exceptions;

public sealed class IdentityException(string message)
    : DomainException(message);