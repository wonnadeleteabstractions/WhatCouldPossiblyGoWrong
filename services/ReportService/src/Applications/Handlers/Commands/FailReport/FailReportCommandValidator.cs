using FluentValidation;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.FailReport;

/// <summary>
///     Validates <see cref="FailReportCommand"/>.
/// </summary>
public sealed class FailReportCommandValidator : AbstractValidator<FailReportCommand>
{
    public FailReportCommandValidator()
    {
        RuleFor(x => x.ExportId)
            .NotEmpty();

        RuleFor(x => x.Reason)
            .NotEmpty();
    }
}