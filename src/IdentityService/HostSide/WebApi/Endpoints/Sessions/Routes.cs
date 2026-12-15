namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Sessions;

internal static class Routes
{
    public const string Sessions = "users/me/sessions";
    public const string CurrentSession = "users/me/sessions/current";
    public const string Session = "users/me/sessions/{sessionId}";
    public const string TerminateOthers = "users/me/sessions/terminate-others";
}
