using WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Hubs;
using WhatCouldPossiblyGoWrong.Shared.HostSide.SignalR.Options;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Registration;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Registration;

/// <summary>
///     Configures the SignalR HTTP request pipeline.
/// </summary>
public static class HostPipelineRegistrar
{
    extension(WebApplication application)
    {
        /// <summary>
        ///     Configures the HTTP request pipeline.
        /// </summary>
        public WebApplication UseHostPipeline(IConfiguration configuration)
        {
            application
                .UseWebModules();

            var hubPath = configuration
                .GetSection(SignalROptions.SectionName)
                .Get<SignalROptions>()!.HubPath;

            application.MapHub<NotificationHub>(hubPath);

            return application;
        }
    }
}