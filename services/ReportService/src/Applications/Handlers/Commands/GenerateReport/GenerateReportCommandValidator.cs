using FluentValidation;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.GenerateReport;

/// <summary>
///     Validates <see cref="GenerateReportCommand"/>.
/// </summary>
public sealed class GenerateReportCommandValidator : AbstractValidator<GenerateReportCommand>
{
    public GenerateReportCommandValidator()
    {
        RuleFor(x => x.ExportId)
            .NotEmpty();
    }
}