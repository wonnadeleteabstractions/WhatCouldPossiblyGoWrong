using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.SignalR.Hubs;

/// <summary>
///     Hub that delivers real-time notifications to the connected user.
/// </summary>
[Authorize]
public sealed class NotificationHub : Hub;