using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Registration;

namespace WhatCouldPossiblyGoWrong.ApiGateway.HostSide.Gateway.Registration;

/// <summary>
///     Configures the gateway HTTP request pipeline.
/// </summary>
public static class HostPipelineRegistrar
{
    extension(WebApplication application)
    {
        /// <summary>
        ///     Configures the HTTP request pipeline.
        /// </summary>
        public WebApplication UseHostPipeline()
        {
            application.UseWebModules();
            application.UseRateLimiter();
            application.MapReverseProxy();

            return application;
        }
    }
}