using WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Storage;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Templates;

/// <summary>
///     Renders email templates by replacing placeholders with model values.
/// </summary>
public static partial class EmailTemplateRenderer
{
    /// <summary>
    ///     Renders an email template using the specified model.
    /// </summary>
    public static RenderedEmail Render(
        EmailTemplate template,
        IReadOnlyDictionary<string, string> model)
    {
        return new RenderedEmail(
            PlaceholderSubstitution.Apply(template.Subject, model, htmlEncode: false),
            PlaceholderSubstitution.Apply(template.HtmlBody, model, htmlEncode: true),
            PlaceholderSubstitution.Apply(template.TextBody, model, htmlEncode: false));
    }
}