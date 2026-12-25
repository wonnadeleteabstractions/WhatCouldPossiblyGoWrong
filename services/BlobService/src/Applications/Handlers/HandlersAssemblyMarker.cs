using System.Reflection;

namespace WhatCouldPossiblyGoWrong.BlobService.Applications.Handlers;

/// <summary>
///     Points to the handlers assembly.
/// </summary>
public static class HandlersAssemblyMarker
{
    public static readonly Assembly Assembly = typeof(HandlersAssemblyMarker).Assembly;
}