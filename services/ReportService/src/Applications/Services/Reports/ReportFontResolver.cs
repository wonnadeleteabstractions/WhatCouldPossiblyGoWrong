using PdfSharp.Fonts;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Options;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Reports;

/// <summary>
///     Supplies the TrueType font reports are written with.
/// </summary>
public sealed class ReportFontResolver : IFontResolver
{
    public const string FamilyName = "ReportSans";
    private const string RegularFace = "ReportSans-Regular";
    private const string BoldFace = "ReportSans-Bold";

    private static readonly string[] RegularCandidates =
    [
        @"C:\Windows\Fonts\arial.ttf",
        "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
        "/usr/share/fonts/dejavu/DejaVuSans.ttf",
        "/usr/share/fonts/ttf-dejavu/DejaVuSans.ttf",
        "/usr/share/fonts/truetype/liberation/LiberationSans-Regular.ttf",
        "/Library/Fonts/Arial.ttf"
    ];

    private static readonly string[] BoldCandidates =
    [
        @"C:\Windows\Fonts\arialbd.ttf",
        "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",
        "/usr/share/fonts/dejavu/DejaVuSans-Bold.ttf",
        "/usr/share/fonts/ttf-dejavu/DejaVuSans-Bold.ttf",
        "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf",
        "/Library/Fonts/Arial Bold.ttf"
    ];

    private static readonly Lock SyncRoot = new();
    private static bool _registered;

    private readonly byte[] _regular;
    private readonly byte[]? _bold;

    private ReportFontResolver(byte[] regular, byte[]? bold)
    {
        _regular = regular;
        _bold = bold;
    }

    /// <summary>
    ///     Registers the resolver with PDFsharp once per process.
    /// </summary>
    public static void EnsureRegistered(ReportOptions options)
    {
        lock (SyncRoot)
        {
            if (_registered)
            {
                return;
            }

            var regular = FindFont(options.FontPath, RegularCandidates)
                ?? throw new ReportRenderingException(
                    $"No font for reports was found. " +
                    $"Set '{ReportOptions.SectionName}:{nameof(ReportOptions.FontPath)}' to a TrueType font with Cyrillic glyphs.");

            var bold = FindFont(options.BoldFontPath, BoldCandidates);

            GlobalFontSettings.FontResolver = new ReportFontResolver(
                File.ReadAllBytes(regular),
                bold is null ? null : File.ReadAllBytes(bold));

            _registered = true;
        }
    }

    /// <inheritdoc />
    public FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic)
    {
        if (bold && _bold is not null)
        {
            return new FontResolverInfo(BoldFace, false, italic);
        }

        return new FontResolverInfo(RegularFace, bold, italic);
    }

    /// <inheritdoc />
    public byte[]? GetFont(string faceName) =>
        faceName == BoldFace ? _bold : _regular;

    private static string? FindFont(string? configured, IEnumerable<string> candidates)
    {
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return File.Exists(configured)
                ? configured
                : throw new ReportRenderingException($"The report font '{configured}' does not exist.");
        }

        return candidates.FirstOrDefault(File.Exists);
    }
}