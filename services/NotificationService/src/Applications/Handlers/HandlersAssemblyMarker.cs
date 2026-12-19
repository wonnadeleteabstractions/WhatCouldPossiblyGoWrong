using System.Reflection;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers;

/// <summary>
///     Points to the handlers assembly.
/// </summary>
public sealed class HandlersAssemblyMarker
{
    public static readonly Assembly Assembly = typeof(HandlersAssemblyMarker).Assembly;
}