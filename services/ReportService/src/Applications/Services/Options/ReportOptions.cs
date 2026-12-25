namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Options;

/// <summary>
///     PDF report configuration options.
/// </summary>
public sealed class ReportOptions
{
    public const string SectionName = "ReportSettings";

    public string AppName { get; set; } = "WhatCouldPossiblyGoWrong";

    public string TemplatesCollection { get; set; } = "document-templates";

    public string? FontPath { get; set; }

    public string? BoldFontPath { get; set; }
}