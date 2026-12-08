using FluentValidation;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.MarkManyNotificationsAsRead;

/// <summary>
///     Validates <see cref="MarkManyNotificationsAsReadCommand"/>.
/// </summary>
public sealed class MarkManyNotificationsAsReadCommandValidator : AbstractValidator<MarkManyNotificationsAsReadCommand>
{
    public const int MaxNotificationsPerRequest = 100;

    public MarkManyNotificationsAsReadCommandValidator()
    {
        RuleFor(x => x.NotificationIds)
            .NotEmpty()
            .Must(ids => ids.Count <= MaxNotificationsPerRequest)
            .WithMessage($"No more than {MaxNotificationsPerRequest} notifications can be marked per request.");

        RuleForEach(x => x.NotificationIds).NotEmpty();
    }
}