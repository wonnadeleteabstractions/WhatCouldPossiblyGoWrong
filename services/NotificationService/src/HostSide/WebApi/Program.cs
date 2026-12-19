using WhatCouldPossiblyGoWrong.NotificationServer.HostSide.WebApi.Registration;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Registration;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;
var environment = builder.Environment;
var host = builder.Host;

services.AddWebApiHost(configuration, environment, host);

var app = builder.Build();

app.UseHostPipeline();
app.UseWebModules();

await app.RunAsync();