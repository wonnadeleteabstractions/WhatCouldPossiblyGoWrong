using System.Reflection;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers;

/// <summary>
///     Points to the handlers assembly.
/// </summary>
public sealed class HandlersAssemblyMarker
{
    public static readonly Assembly Assembly = typeof(HandlersAssemblyMarker).Assembly;
}