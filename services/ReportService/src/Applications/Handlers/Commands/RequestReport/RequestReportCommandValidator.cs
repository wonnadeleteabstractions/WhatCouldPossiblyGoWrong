using FluentValidation;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Enums;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.RequestReport;

/// <summary>
///     Validates <see cref="RequestReportCommand"/>.
/// </summary>
public sealed class RequestReportCommandValidator : AbstractValidator<RequestReportCommand>
{
    public RequestReportCommandValidator()
    {
        RuleFor(x => x.Type)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .IsEnumName(typeof(ReportType), caseSensitive: false);

        RuleFor(x => x.SubjectId)
            .Null()
            .When(x => IsType(x, ReportType.MedicalCard))
            .WithMessage("A medical card report does not take a subject ID.");

        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .When(x => IsType(x, ReportType.VisitSummary) || IsType(x, ReportType.Referral))
            .WithMessage("The encounter ID (VisitSummary) or the referral ID (Referral) is required.");
    }

    private static bool IsType(RequestReportCommand command, ReportType type) =>
        Enum.TryParse<ReportType>(command.Type, ignoreCase: true, out var parsed) && parsed == type;
}