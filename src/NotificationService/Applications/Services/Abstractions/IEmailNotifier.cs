namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;

/// <summary>
///     Defines email notification delivery operations.
/// </summary>
public interface IEmailNotifier
{
    /// <summary>
    ///     Sends an email using the specified template and model.
    /// </summary>
    Task<string?> SendAsync(
        string to,
        string template,
        IReadOnlyDictionary<string, string> model,
        CancellationToken cancellationToken);
}