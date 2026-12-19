using Microsoft.Extensions.DependencyInjection;

namespace WhatCouldPossiblyGoWrong.Shared.Common.Authorization.Registration;

/// <summary>
///     Registrar for authorization-related services.
/// </summary>
public static class AuthorizationRegistrar
{
    /// <summary>
    ///     Registers services related to user session management and authorization context.
    /// </summary>
    public static IServiceCollection AddUserSessions(
        this IServiceCollection services,
        Func<IServiceProvider, ICurrentUserSession> factory)
    {
        services.AddScoped(factory);
        return services;
    }
}