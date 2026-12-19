using FluentValidation;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Notifications;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers.Commands.CreateNotification;

/// <summary>
///     Validates <see cref="CreateNotificationCommand"/>.
/// </summary>
public sealed class CreateNotificationCommandValidator : AbstractValidator<CreateNotificationCommand>
{
    public CreateNotificationCommandValidator()
    {
        RuleFor(x => x.SourceId)
            .NotEmpty();

        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(type => NotificationCatalog.Definitions.ContainsKey(type))
            .WithMessage("Unknown notification type '{PropertyValue}'.");

        RuleFor(x => x.SourceType)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Data).NotNull();

        RuleFor(x => x.RecipientEmail)
            .EmailAddress()
            .MaximumLength(320)
            .When(x => !string.IsNullOrWhiteSpace(x.RecipientEmail));
    }
}