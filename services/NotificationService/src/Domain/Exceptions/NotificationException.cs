using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;

public sealed class NotificationException(string message)
    : DomainException(message);