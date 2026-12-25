using WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Handlers.Commands.RequestReport;

/// <summary>
///     Command to request a PDF report of the patient's records.
/// </summary>
public sealed record RequestReportCommand(
    Guid PatientId,
    Guid RequesterId,
    string Type,
    Guid? SubjectId) : ICommand<ReportExportAcceptedResponse>;