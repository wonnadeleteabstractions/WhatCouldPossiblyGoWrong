using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Templates;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;

/// <summary>
///     Source of email templates.
/// </summary>
public interface IEmailTemplateStorage
{
    /// <summary>
    ///     Returns the template with the given name.
    /// </summary>
    ValueTask<EmailTemplate> GetAsync(
        string name,
        CancellationToken cancellationToken);
}