namespace WhatCouldPossiblyGoWrong.Shared.HostSide.SignalR.Options;

/// <summary>
///     SignalR configuration options.
/// </summary>
public sealed class SignalROptions
{
    public const string SectionName = "SignalRSetting";

    public string HubPath { get; set; } = "/hubs";

    public string ChannelName { get; set; } = "wcpgw-default-channel";

    public TimeSpan KeepAliveInterval { get; set; } = TimeSpan.FromSeconds(15);

    public TimeSpan ClientTimeoutInterval { get; set; } = TimeSpan.FromSeconds(30);

    public long MaximumReceiveMessageSize { get; set; } = 32 * 1024; // 32 KB

    public string RedisConnectionString { get; set; } = "localhost:6379";

    public string? RedisPassword { get; set; } = string.Empty;
}
