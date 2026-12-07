using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Templates;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Storage;

/// <summary>
///     Provides file-based email template storage with in-memory caching.
/// </summary>
public sealed partial class FileEmailTemplateStorage : IEmailTemplateStorage
{
    private static readonly string Directory = Path.Combine(AppContext.BaseDirectory, "Emails", "Templates");
    private readonly ConcurrentDictionary<string, EmailTemplate> _cache = [];

    /// <inheritdoc />
    public async ValueTask<EmailTemplate> GetAsync(
        string name,
        CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue(name, out var cached))
        {
            return cached;
        }

        if (name.Length == 0 || name.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_')))
        {
            throw new ArgumentException($"Invalid email template name '{name}'.", nameof(name));
        }

        var html = await File.ReadAllTextAsync(Path.Combine(Directory, $"{name}.html"), cancellationToken);
        var text = await File.ReadAllTextAsync(Path.Combine(Directory, $"{name}.txt"), cancellationToken);

        var subjectMatch = TitleTag().Match(html);

        if (!subjectMatch.Success)
        {
            throw new InvalidOperationException($"Email template '{name}' has no <title> to use as subject.");
        }

        var template = new EmailTemplate(subjectMatch.Groups["subject"].Value, html, text);
        return _cache.GetOrAdd(name, template);
    }

    [GeneratedRegex(@"<title>\s*(?<subject>.*?)\s*</title>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant)]
    private static partial Regex TitleTag();
}