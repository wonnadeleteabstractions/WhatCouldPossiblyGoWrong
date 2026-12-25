using WhatCouldPossiblyGoWrong.ClinicalService.HostSide.Consumers.Registration;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Registration;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;
var environment = builder.Environment;
var host = builder.Host;

services.AddConsumersHost(configuration, environment, host);

var app = builder.Build();

app.UseWebModules();

await app.RunAsync();