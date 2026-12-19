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
    TestNotificationRequest? request,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider,
    CancellationToken cancellationToken) =>
{
    var @event = new TestEvent(
        request?.RecipientUserId ?? TestRecipient.UserId,
        request?.RecipientEmail ?? TestRecipient.Email,
        request?.UserName ?? TestRecipient.UserName,
        request?.Message ?? "This is a test message",
        timeProvider.GetUtcNow());

    await eventPublisher.PublishAsync(@event, cancellationToken);
    Console.WriteLine($"Event {@event.EventId} sent to user {@event.RecipientUserId}");

    return Results.Accepted(value: new { @event.EventId, @event.RecipientUserId, @event.RecipientEmail });
});

await app.RunAsync();

/// <summary>
///     Optional body of POST /notifications; every omitted field falls back to <see cref="TestRecipient"/>.
/// </summary>
internal sealed record TestNotificationRequest(
    Guid? RecipientUserId,
    string? RecipientEmail,
    string? UserName,
    string? Message);

/// <summary>
///     Default recipient of test notifications (identity_service."Users").
/// </summary>
internal static class TestRecipient
{
    public static readonly Guid UserId = Guid.Parse("d91dff5e-9309-4252-b4d4-ded009456d8d");
    public const string Email = "backstabslashnotes@proton.me";
    public const string UserName = "";
}
