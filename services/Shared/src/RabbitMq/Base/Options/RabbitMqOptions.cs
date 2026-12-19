namespace WhatCouldPossiblyGoWrong.Shared.RabbitMq.Options;

/// <summary>
///     RabbitMQ configuration options.
/// </summary>
public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMqSetting";

    public string HostName { get; set; } = "localhost";

    public int Port { get; set; } = 5672;

    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string VirtualHost { get; set; } = "/";

    public int ConcurrentMessageLimit { get; init; } = 8;

    public int PrefetchCount { get; init; } = 16;

    public int RetryLimit { get; init; } = 5;
}