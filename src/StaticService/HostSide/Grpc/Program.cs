using WhatCouldPossiblyGoWrong.StaticService.HostSide.Grpc;
using WhatCouldPossiblyGoWrong.StaticService.Providers;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

services
    .AddAllLayers(configuration)
    .AddGrpc(options =>
    {
        options.Interceptors.Add<ExceptionMappingInterceptor>();
    });

var app = builder.Build();
app.MapGrpcService<StaticFilesGrpcService>();

await app.RunAsync();