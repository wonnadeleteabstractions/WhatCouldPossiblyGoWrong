using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Options;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Reports;

/// <summary>
///     Fills AcroForm text fields with PDFsharp.
/// </summary>
public sealed partial class PdfFormRenderer(
    IOptions<ReportOptions> reportOptions) : IPdfFormRenderer
{
    private const double DefaultFontSize = 9;
    private const double MinFontSize = 6;
    private const double FontSizeStep = 0.5;
    private const double Padding = 2;
    private const int MultilineFlag = 1 << 12;
    private const string Ellipsis = "…";

    private readonly ReportOptions _options = reportOptions.Value;

    /// <inheritdoc />
    public byte[] Render(
        ReadOnlySpan<byte> template,
        IReadOnlyDictionary<string, string?> values)
    {
        ReportFontResolver.EnsureRegistered(_options);

        using var document = Open(template);

        foreach (var page in document.Pages)
        {
            FillPage(page, values);
        }

        document.Internals.Catalog.Elements.Remove("/AcroForm");

        using var output = new MemoryStream();
        document.Save(output, false);

        return output.ToArray();
    }

    private static PdfDocument Open(ReadOnlySpan<byte> template)
    {
        try
        {
            return PdfReader.Open(new MemoryStream(template.ToArray()), PdfDocumentOpenMode.Modify);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            throw new ReportRenderingException("The report template is not a valid PDF document.", exception);
        }
    }

    private static void FillPage(
        PdfPage page,
        IReadOnlyDictionary<string, string?> values)
    {
        var annotations = page.Elements.GetArray("/Annots");

        if (annotations is null)
        {
            return;
        }

        var widgets = annotations.Elements
            .Select(item => (Item: item, Annotation: Resolve(item) as PdfDictionary))
            .Where(entry => entry.Annotation?.Elements.GetName("/Subtype") == "/Widget")
            .ToList();

        if (widgets.Count == 0)
        {
            return;
        }

        using (var graphics = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append))
        {
            foreach (var (_, widget) in widgets)
            {
                if (values.TryGetValue(FieldName(widget!), out var value) && !string.IsNullOrWhiteSpace(value))
                {
                    DrawField(graphics, page.Height.Point, widget!, value.Trim());
                }
            }
        }

        foreach (var (item, _) in widgets)
        {
            annotations.Elements.Remove(item);
        }

        if (annotations.Elements.Count == 0)
        {
            page.Elements.Remove("/Annots");
        }
    }

    private static void DrawField(
        XGraphics graphics,
        double pageHeight,
        PdfDictionary widget,
        string value)
    {
        var rectangle = widget.Elements.GetRectangle("/Rect");
        var left = Math.Min(rectangle.X1, rectangle.X2);
        var top = Math.Max(rectangle.Y1, rectangle.Y2);
        var width = Math.Abs(rectangle.X2 - rectangle.X1);
        var height = Math.Abs(rectangle.Y2 - rectangle.Y1);

        var box = new XRect(left + Padding, pageHeight - top, Math.Max(width - (2 * Padding), 1), height);
        var appearance = Appearance.Parse(Inherited(widget, "/DA") as PdfString);
        var alignment = (Inherited(widget, "/Q") as PdfInteger)?.Value switch
        {
            1 => XStringAlignment.Center,
            2 => XStringAlignment.Far,
            _ => XStringAlignment.Near
        };
        var isMultiline = ((Inherited(widget, "/Ff") as PdfInteger)?.Value & MultilineFlag) != 0;
        var brush = new XSolidBrush(appearance.Color);

        if (isMultiline)
        {
            DrawMultiline(graphics, box, value, appearance, alignment, brush);
        }
        else
        {
            DrawSingleLine(graphics, box, value, appearance, alignment, brush);
        }
    }

    private static void DrawSingleLine(
        XGraphics graphics,
        XRect box,
        string value,
        Appearance appearance,
        XStringAlignment alignment,
        XBrush brush)
    {
        var text = WhitespaceRun().Replace(value, " ");
        var size = appearance.FontSize;
        var font = CreateFont(size, appearance.IsBold);

        while (size > MinFontSize && graphics.MeasureString(text, font).Width > box.Width)
        {
            size -= FontSizeStep;
            font = CreateFont(size, appearance.IsBold);
        }

        var format = new XStringFormat { Alignment = alignment, LineAlignment = XLineAlignment.Center };
        graphics.DrawString(Truncate(graphics, text, font, box.Width), font, brush, box, format);
    }

    private static void DrawMultiline(
        XGraphics graphics,
        XRect box,
        string value,
        Appearance appearance,
        XStringAlignment alignment,
        XBrush brush)
    {
        var area = new XRect(box.X, box.Y + Padding, box.Width, Math.Max(box.Height - (2 * Padding), 1));
        var size = appearance.FontSize;
        var font = CreateFont(size, appearance.IsBold);
        var lines = Wrap(graphics, value, font, area.Width);

        while (size > MinFontSize && lines.Count * font.GetHeight() > area.Height)
        {
            size -= FontSizeStep;
            font = CreateFont(size, appearance.IsBold);
            lines = Wrap(graphics, value, font, area.Width);
        }

        var lineHeight = font.GetHeight();
        var visibleLines = Math.Max(1, (int)Math.Floor(area.Height / lineHeight));
        var format = new XStringFormat { Alignment = alignment, LineAlignment = XLineAlignment.Near };

        for (var i = 0; i < Math.Min(lines.Count, visibleLines); i++)
        {
            var line = i == visibleLines - 1 && lines.Count > visibleLines
                ? Truncate(graphics, lines[i] + Ellipsis, font, area.Width)
                : lines[i];

            var lineBox = new XRect(area.X, area.Y + (i * lineHeight), area.Width, lineHeight);
            graphics.DrawString(line, font, brush, lineBox, format);
        }
    }

    private static List<string> Wrap(XGraphics graphics, string text, XFont font, double width)
    {
        var lines = new List<string>();

        foreach (var paragraph in text.ReplaceLineEndings("\n").Split('\n'))
        {
            var line = string.Empty;

            foreach (var word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var candidate = line.Length == 0 ? word : $"{line} {word}";

                if (graphics.MeasureString(candidate, font).Width <= width)
                {
                    line = candidate;
                    continue;
                }

                if (line.Length > 0)
                {
                    lines.Add(line);
                }

                line = word;

                while (line.Length > 1 && graphics.MeasureString(line, font).Width > width)
                {
                    var fit = line.Length - 1;

                    while (fit > 1 && graphics.MeasureString(line[..fit], font).Width > width)
                    {
                        fit--;
                    }

                    lines.Add(line[..fit]);
                    line = line[fit..];
                }
            }

            lines.Add(line);
        }

        return lines;
    }

    private static string Truncate(XGraphics graphics, string text, XFont font, double width)
    {
        if (graphics.MeasureString(text, font).Width <= width)
        {
            return text;
        }

        var body = text.EndsWith(Ellipsis, StringComparison.Ordinal) ? text[..^Ellipsis.Length] : text;

        while (body.Length > 0 && graphics.MeasureString(body + Ellipsis, font).Width > width)
        {
            body = body[..^1];
        }

        return body.TrimEnd() + Ellipsis;
    }

    private static XFont CreateFont(double size, bool isBold) =>
        new(
            ReportFontResolver.FamilyName,
            size,
            isBold ? XFontStyleEx.Bold : XFontStyleEx.Regular,
            new XPdfFontOptions(PdfFontEncoding.Unicode));

    private static string FieldName(PdfDictionary widget)
    {
        var parts = new List<string>();

        for (var node = widget; node is not null; node = Parent(node))
        {
            var partialName = node.Elements.GetString("/T");

            if (!string.IsNullOrEmpty(partialName))
            {
                parts.Add(partialName);
            }
        }

        parts.Reverse();

        return string.Join('.', parts);
    }

    private static PdfItem? Inherited(PdfDictionary widget, string key)
    {
        for (var node = widget; node is not null; node = Parent(node))
        {
            if (node.Elements.ContainsKey(key))
            {
                return Resolve(node.Elements[key]);
            }
        }

        return null;
    }

    private static PdfDictionary? Parent(PdfDictionary node) =>
        Resolve(node.Elements["/Parent"]) as PdfDictionary;

    private static PdfItem? Resolve(PdfItem? item) =>
        item is PdfReference reference ? reference.Value : item;

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRun();

    /// <summary>
    ///     Font size, weight and color from a default appearance string.
    /// </summary>
    private sealed partial record Appearance(
        double FontSize,
        bool IsBold,
        XColor Color)
    {
        public static Appearance Parse(PdfString? defaultAppearance)
        {
            var value = defaultAppearance?.Value ?? string.Empty;
            var font = FontOperator().Match(value);
            var rgb = RgbOperator().Match(value);
            var gray = GrayOperator().Match(value);

            var size = font.Success ? Number(font.Groups["size"].Value) : 0;
            var color = rgb.Success
                ? XColor.FromArgb(Channel(rgb.Groups["r"].Value), Channel(rgb.Groups["g"].Value), Channel(rgb.Groups["b"].Value))
                : gray.Success
                    ? XColor.FromGrayScale(Number(gray.Groups["g"].Value))
                    : XColors.Black;

            return new Appearance(
                size > 0 ? size : DefaultFontSize,
                font.Success && font.Groups["name"].Value.Contains("Bold", StringComparison.OrdinalIgnoreCase),
                color);
        }

        private static double Number(string value) =>
            double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);

        private static int Channel(string value) =>
            (int)Math.Round(Math.Clamp(Number(value), 0, 1) * 255);

        [GeneratedRegex(@"/(?<name>[^\s/]+)\s+(?<size>[\d.]+)\s+Tf")]
        private static partial Regex FontOperator();

        [GeneratedRegex(@"(?<r>[\d.]+)\s+(?<g>[\d.]+)\s+(?<b>[\d.]+)\s+rg")]
        private static partial Regex RgbOperator();

        [GeneratedRegex(@"(?<![\d.]\s)(?<g>[\d.]+)\s+g(?!\w)")]
        private static partial Regex GrayOperator();
    }
}