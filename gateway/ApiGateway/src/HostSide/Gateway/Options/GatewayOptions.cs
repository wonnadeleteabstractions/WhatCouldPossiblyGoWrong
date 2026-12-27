namespace WhatCouldPossiblyGoWrong.ApiGateway.HostSide.Gateway.Options;

/// <summary>
///     Gateway configuration options.
/// </summary>
public class GatewayOptions
{
    public const string SectionName = "GatewaySettings";

    public string HubsPath { get; init; } = "/hubs";

    public int SensitivePermitLimit { get; init; } = 10;

    public TimeSpan SensitiveWindow { get; init; } = TimeSpan.FromMinutes(1);
}