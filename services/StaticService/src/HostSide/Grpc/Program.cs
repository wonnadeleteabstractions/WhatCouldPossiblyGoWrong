using System.Reflection;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Registration;
using WhatCouldPossiblyGoWrong.StaticService.HostSide.Grpc;
using WhatCouldPossiblyGoWrong.StaticService.Providers;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;
var environment = builder.Environment;
var host = builder.Host;
var assembly = Assembly.GetExecutingAssembly();

services
    .AddAllLayers(configuration)
    .AddWebModules(configuration, environment, host, options =>
    {
        options
            .FromAssemblies(assembly)
            .UseLogging();
    })
    .AddGrpc(options =>
    {
        options.Interceptors.Add<ExceptionMappingInterceptor>();
    });

var app = builder.Build();
app.MapGrpcService<StaticFilesGrpcService>();

await app.RunAsync();