namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;

/// <summary>
///     Fills PDF form templates.
/// </summary>
public interface IPdfFormRenderer
{
    /// <summary>
    ///     Writes the values into the form fields of the template and flattens the form.
    /// </summary>
    byte[] Render(
        ReadOnlySpan<byte> template,
        IReadOnlyDictionary<string, string?> values);
}