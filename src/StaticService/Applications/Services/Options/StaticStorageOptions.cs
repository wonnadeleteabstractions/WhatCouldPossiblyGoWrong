namespace WhatCouldPossiblyGoWrong.StaticService.Applications.Services.Options;

/// <summary>
///     Static storage configuration options.
/// </summary>
public sealed class StaticStorageOptions
{
    public const string SectionName = "StaticStorageSettings";

    public string RootPath { get; set; } = Path.Combine(AppContext.BaseDirectory, "Files");
}