namespace WhatCouldPossiblyGoWrong.StaticService.Applications.Services;

/// <summary>
///     Rules of safe collection and file names.
/// </summary>
public static class StaticFilePathRules
{
    public const int MaxCollectionLength = 100;

    public const int MaxNameLength = 200;

    public static bool IsSafeSegment(string value) =>
        !string.IsNullOrEmpty(value)
        && !value.StartsWith('.')
        && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.');
}