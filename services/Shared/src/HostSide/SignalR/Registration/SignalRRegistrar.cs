using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;
using WhatCouldPossiblyGoWrong.Shared.HostSide.SignalR.Helpers;
using WhatCouldPossiblyGoWrong.Shared.HostSide.SignalR.Options;

namespace WhatCouldPossiblyGoWrong.Shared.HostSide.SignalR.Registration;

/// <summary>
///     Registers SignalR services. 
/// </summary>
public static class SignalRRegistrar
{
    private const string AccessTokenQueryParameterName = "access_token";

    /// <summary>
    ///     Adds SignalR services configured with MessagePack and a Redis backplane.
    /// </summary>
    public static IServiceCollection AddSignalR(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment,
        string authScheme = JwtBearerDefaults.AuthenticationScheme)
    {
        var options = configuration
            .GetSection(SignalROptions.SectionName)
            .Get<SignalROptions>()
            ?? throw new InvalidOperationException(
                $"Section '{SignalROptions.SectionName}' is not configured.");

        if (string.IsNullOrWhiteSpace(options.RedisConnectionString))
        {
            throw new InvalidOperationException(
                $"Section '{SignalROptions.SectionName}' is not configured with a valid Redis connection string for the backplane.");
        }

        services
            .AddSingleton<IUserIdProvider, UserIdProvider>()
            .PostConfigure<JwtBearerOptions>(authScheme, jwtOptions =>
            {
                AcceptQueryStringToken(jwtOptions, options.HubPath);
            })
            .AddSignalR(hub =>
            {
                hub.KeepAliveInterval = options.KeepAliveInterval;
                hub.ClientTimeoutInterval = options.ClientTimeoutInterval;
                hub.MaximumReceiveMessageSize = options.MaximumReceiveMessageSize;

                if (environment.IsDevelopment())
                {
                    hub.EnableDetailedErrors = true;
                }
            })
            .AddMessagePackProtocol()
            .AddStackExchangeRedis(redis =>
            {
                redis.Configuration = ConfigurationOptions.Parse(options.RedisConnectionString);
                redis.Configuration.AbortOnConnectFail = false;
                redis.Configuration.ChannelPrefix = RedisChannel.Literal(options.ChannelName);

                if (!string.IsNullOrWhiteSpace(options.RedisPassword))
                {
                    redis.Configuration.Password = options.RedisPassword;
                }
            });

        return services;
    }

    /// <summary>
    ///     Reads the access token from the query string for SignalR connections and sets it in the JWT options.
    /// </summary>
    private static void AcceptQueryStringToken(JwtBearerOptions jwtOptions, string hubsPathPrefix)
    {
        jwtOptions.Events ??= new JwtBearerEvents();
        var next = jwtOptions.Events.OnMessageReceived;

        jwtOptions.Events.OnMessageReceived = async context =>
        {
            var accessToken = context.Request.Query[AccessTokenQueryParameterName].ToString();

            if (!string.IsNullOrWhiteSpace(accessToken) &&
                context.HttpContext.Request.Path.StartsWithSegments(hubsPathPrefix))
            {
                context.Token = accessToken;
            }

            if (next is not null)
            {
                await next(context);
            }
        };
    }
}