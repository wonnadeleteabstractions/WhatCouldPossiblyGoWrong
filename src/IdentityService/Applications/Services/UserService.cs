using Microsoft.Extensions.Logging;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services;

public sealed class UserService(
    ILogger<UserService> logger) : IUserService
{
}