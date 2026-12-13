using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Registration;
using WhatCouldPossiblyGoWrong.TempService.Contracts.Events;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

services
    .AddSingleton(TimeProvider.System)
    .AddRabbitMq(configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("/notifications", async (
    IEventPublisher eventPublisher,
    TimeProvider timeProvider,
    CancellationToken cancellationToken) =>
{
    var @event = new TestEvent(
        Guid.Parse("742078f7-2c00-4bc1-b48d-9407b562eb91"),
        "testevent@gmail.com",
        "testuser",
        "This is a test message",
        timeProvider.GetUtcNow());

    await eventPublisher.PublishAsync(@event, cancellationToken);
    Console.WriteLine("Event sent");
});

await app.RunAsync();