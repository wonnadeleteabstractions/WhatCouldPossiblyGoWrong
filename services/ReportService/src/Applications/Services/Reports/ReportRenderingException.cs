namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Reports;

/// <summary>
///     Thrown when a report cannot be rendered, e.g. the template is broken or no font is available.
/// </summary>
public sealed class ReportRenderingException(string message, Exception? innerException = null)
    : Exception(message, innerException);