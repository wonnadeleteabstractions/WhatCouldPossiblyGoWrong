namespace WhatCouldPossiblyGoWrong.StaticService.Applications.Services;

/// <summary>
///     Content of a static file together with its content type.
/// </summary>
public sealed record StaticFile(
    byte[] Content,
    string ContentType);