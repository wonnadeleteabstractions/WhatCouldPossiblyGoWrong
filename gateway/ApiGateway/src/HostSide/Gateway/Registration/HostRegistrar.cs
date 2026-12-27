using System.Reflection;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration.Json;
using WhatCouldPossiblyGoWrong.ApiGateway.HostSide.Gateway.Constants;
using WhatCouldPossiblyGoWrong.ApiGateway.HostSide.Gateway.Options;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Registration;
using Yarp.ReverseProxy.Transforms;

namespace WhatCouldPossiblyGoWrong.ApiGateway.HostSide.Gateway.Registration;

/// <summary>
///     Registers gateway services.
/// </summary>
public static class HostRegistrar
{
    private const string ReverseProxySection = "ReverseProxy";
    private const string RoutesDirectory = "Routes";
    private const string RoutesPattern = "yarp.*.json";
    private const string AppSettingsFile = "appsettings.json";
    private const string AccessTokenQuery = "access_token";
    private const string OriginHeader = "Origin";

    extension(ConfigurationManager configuration)
    {
        /// <summary>
        ///     Loads Routes/yarp.*.json right after appsettings.json, so environment files can still override them.
        /// </summary>
        public ConfigurationManager AddGatewayRoutes(IHostEnvironment environment)
        {
            var directory = Path.Combine(environment.ContentRootPath, RoutesDirectory);

            var index = configuration.Sources
                .Select((source, position) => (source, position))
                .Where(item => item.source is JsonConfigurationSource { Path: AppSettingsFile })
                .Select(item => item.position + 1)
                .FirstOrDefault();

            foreach (var file in Directory.EnumerateFiles(directory, RoutesPattern).Order(StringComparer.Ordinal))
            {
                var source = new JsonConfigurationSource { Path = file, Optional = false, ReloadOnChange = true };

                source.ResolveFileProvider();
                configuration.Sources.Insert(index++, source);
            }

            return configuration;
        }
    }

    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Adds all services required by the gateway host.
        /// </summary>
        public IServiceCollection AddGatewayHost(
            IConfiguration configuration,
            IWebHostEnvironment environment,
            IHostBuilder host)
        {
            var assembly = Assembly.GetExecutingAssembly();

            var options = configuration
                .GetSection(GatewayOptions.SectionName)
                .Get<GatewayOptions>() ?? new GatewayOptions();

            services
                .AddWebModules(configuration, environment, host, modules =>
                {
                    modules
                        .FromAssemblies(assembly)
                        .UseLogging()
                        .UseExceptionHandling()
                        .UseCors()
                        .UseUserSessions()
                        .UseHealthChecks(_ => { });
                })
                .AcceptHubAccessToken(options.HubsPath)
                .AddGatewayPolicies(options)
                .AddReverseProxy()
                .LoadFromConfig(configuration.GetSection(ReverseProxySection))
                // CORS is answered here, so the services must not add their own CORS headers as well.
                .AddTransforms(context => context.AddRequestHeaderRemove(OriginHeader));

            return services;
        }

        private IServiceCollection AddGatewayPolicies(GatewayOptions options)
        {
            services.AddAuthorizationBuilder()
                .AddPolicy(GatewayPolicies.Authenticated, policy => policy.RequireAuthenticatedUser());

            services.AddRateLimiter(limiter =>
            {
                limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                limiter.AddPolicy(GatewayPolicies.Sensitive, context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = options.SensitivePermitLimit,
                        Window = options.SensitiveWindow,
                        QueueLimit = 0
                    }));
            });

            return services;
        }

        /// <summary>
        ///     Browsers cannot set headers on WebSocket requests, so SignalR sends the token in the query string.
        /// </summary>
        private IServiceCollection AcceptHubAccessToken(string hubsPath)
        {
            return services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, jwt =>
            {
                jwt.Events ??= new JwtBearerEvents();
                var next = jwt.Events.OnMessageReceived;

                jwt.Events.OnMessageReceived = async context =>
                {
                    var token = context.Request.Query[AccessTokenQuery].ToString();

                    if (!string.IsNullOrWhiteSpace(token) && context.Request.Path.StartsWithSegments(hubsPath))
                    {
                        context.Token = token;
                    }

                    if (next is not null)
                    {
                        await next(context);
                    }
                };
            });
        }
    }
}