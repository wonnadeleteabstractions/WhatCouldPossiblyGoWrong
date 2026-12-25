using System.Reflection;
using WhatCouldPossiblyGoWrong.BlobService.HostSide.Grpc;
using WhatCouldPossiblyGoWrong.BlobService.Providers;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Registration;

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
app.MapGrpcService<BlobFilesGrpcService>();

await app.RunAsync();
