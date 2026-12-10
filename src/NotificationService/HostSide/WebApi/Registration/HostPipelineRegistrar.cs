using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints.Registration;

namespace WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Registration;

/// <summary>
///     Configures the WebApi HTTP request pipeline.
/// </summary>
public static class HostPipelineRegistrar
{
    private const string ApiPrefix = "/api";

    extension(WebApplication application)
    {
        /// <summary>
        ///     Configures the HTTP request pipeline.
        /// </summary>
        public WebApplication UseHostPipeline()
        {
            if (application.Environment.IsDevelopment())
            {
                application.MapOpenApi();
            }

            application
                .MapGroup(ApiPrefix)
                .WithRateLimit()
                .WithThrottle()
                .MapEndpoints();

            return application;
        }
    }
}