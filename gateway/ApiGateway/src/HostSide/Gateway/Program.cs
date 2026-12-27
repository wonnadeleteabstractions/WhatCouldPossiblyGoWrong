using WhatCouldPossiblyGoWrong.ApiGateway.HostSide.Gateway.Registration;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;
var environment = builder.Environment;
var host = builder.Host;

configuration.AddGatewayRoutes(environment);
services.AddGatewayHost(configuration, environment, host);

var app = builder.Build();

app.UseHostPipeline();

await app.RunAsync();