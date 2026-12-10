using WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Registration;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;
var environment = builder.Environment;
var host = builder.Host;

services.AddSignalRHost(configuration, environment, host);

var app = builder.Build();
app.UseHostPipeline(configuration);

await app.RunAsync();