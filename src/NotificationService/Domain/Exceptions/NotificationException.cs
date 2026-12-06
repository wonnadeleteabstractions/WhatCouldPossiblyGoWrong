namespace WhatCouldPossiblyGoWrong.NotificationService.Domain.Exceptions;

public sealed class NotificationException(string message)
    : Exception(message);