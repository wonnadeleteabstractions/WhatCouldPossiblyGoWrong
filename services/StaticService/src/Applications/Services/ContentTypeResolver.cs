using System.Collections.Frozen;

namespace WhatCouldPossiblyGoWrong.StaticService.Applications.Services;

/// <summary>
///     Resolves the content type by file extension.
/// </summary>
public static class ContentTypeResolver
{
    private static readonly FrozenDictionary<string, string> ContentTypes =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".html"] = "text/html; charset=utf-8",
            [".txt"] = "text/plain; charset=utf-8",
            [".css"] = "text/css; charset=utf-8",
            [".json"] = "application/json",
            [".svg"] = "image/svg+xml",
            [".png"] = "image/png",
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".pdf"] = "application/pdf"
        }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    public static string Resolve(string fileName) =>
        ContentTypes.TryGetValue(Path.GetExtension(fileName), out var type)
            ? type
            : "application/octet-stream";
}