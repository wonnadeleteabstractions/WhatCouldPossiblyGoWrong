using System.Reflection;
using System.Reflection.Metadata;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Handlers;

public sealed class HandlersAssemblyMarker
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}