namespace WhatCouldPossiblyGoWrong.IdentityService.HostSide.WebApi.Endpoints.Users;

internal static class Routes
{
    public const string CurrentUser = "users/me";
    public const string User = "users/{userId:guid}";
    public const string Email = "users/me/email";
    public const string EmailVerification = "users/me/email/verification";
}
