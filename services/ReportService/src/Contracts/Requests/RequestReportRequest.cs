namespace WhatCouldPossiblyGoWrong.ReportService.Contracts.Requests;

/// <summary>
///     Request to generate a PDF report (type: MedicalCard, VisitSummary or Referral).
///     <paramref name="SubjectId"/> is the encounter ID for VisitSummary, the referral ID for Referral,
///     and is omitted for MedicalCard.
/// </summary>
public sealed record RequestReportRequest(
    string Type,
    Guid? SubjectId);