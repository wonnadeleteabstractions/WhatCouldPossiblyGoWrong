namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;

/// <summary>
///     Source of PDF document templates.
/// </summary>
public interface IDocumentTemplateProvider
{
    /// <summary>
    ///     Returns the content of the template with the given file name.
    /// </summary>
    ValueTask<byte[]> GetAsync(
        string name,
        CancellationToken cancellationToken);
}