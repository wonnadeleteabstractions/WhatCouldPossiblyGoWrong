using System.Text.RegularExpressions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Templates;
using WhatCouldPossiblyGoWrong.StaticService.Contracts;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Storage;

/// <summary>
///     Loads email templates from the static service.
/// </summary>
public sealed partial class GrpcEmailTemplateStorage(
    StaticFileClient files,
    StaticContentCache cache) : IEmailTemplateStorage
{
    /// <inheritdoc />
    public async ValueTask<EmailTemplate> GetAsync(
        string name,
        CancellationToken cancellationToken) =>
        await cache.GetOrLoadAsync(
            $"email-template:{name}",
            token => LoadAsync(name, token),
            cancellationToken);

    private async Task<EmailTemplate> LoadAsync(string name, CancellationToken cancellationToken)
    {
        var htmlTask = files.GetTextAsync(StaticCollections.EmailTemplates, $"{name}.html", cancellationToken);
        var textTask = files.GetTextAsync(StaticCollections.EmailTemplates, $"{name}.txt", cancellationToken);

        await Task.WhenAll(htmlTask, textTask);

        var html = await htmlTask;
        var text = await textTask;

        var title = TitleTag().Match(html);

        if (!title.Success)
        {
            throw new InvalidOperationException(
                $"Email template '{name}' has no <title> to use as subject.");
        }

        return new EmailTemplate(title.Groups["subject"].Value, html, text);
    }

    [GeneratedRegex(@"<title>\s*(?<subject>.*?)\s*</title>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant)]
    private static partial Regex TitleTag();
}