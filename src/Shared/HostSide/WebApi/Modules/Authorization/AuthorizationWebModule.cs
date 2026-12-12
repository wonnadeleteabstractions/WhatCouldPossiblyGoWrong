using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization.Registration;
using WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.Base;

namespace WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.Authorization;

/// <summary>
///     Registers JWT bearer authentication and <see cref="Common.Authorization.ICurrentUserSession"/>
///     resolved from the current HTTP request.
/// </summary>
public sealed class AuthorizationWebModule : IWebModule
{
    private const string RoleClaim = "role";
    private const string NameClaim = "sub";

    public int Order => WebModuleOrder.Authorization;

    public void MountServices(WebModuleContext context)
    {
        var options = context.Configuration
            .GetSection(JwtOptions.SectionName)
            .Get<JwtOptions>()
            ?? throw new InvalidOperationException(
                $"Section '{JwtOptions.SectionName}' is not configured.");

        if (string.IsNullOrWhiteSpace(options.SigningKey) && string.IsNullOrWhiteSpace(options.Authority))
        {
            throw new InvalidOperationException(
                $"Section '{JwtOptions.SectionName}' requires either 'SigningKey' or 'Authority'.");
        }

        context.Services
            .AddHttpContextAccessor()
            .AddUserSessions(HttpUserSessionFactory.Create);

        context.Services.AddAuthorization();

        context.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(jwt => ConfigureJwt(jwt, options));
    }

    public void MountPipeline(IApplicationBuilder app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
    }

    private static void ConfigureJwt(JwtBearerOptions jwt, JwtOptions options)
    {
        jwt.MapInboundClaims = false;
        jwt.RequireHttpsMetadata = options.RequireHttpsMetadata;

        if (!string.IsNullOrWhiteSpace(options.Authority))
        {
            jwt.Authority = options.Authority;
        }

        jwt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = options.Issuer,
            ValidateAudience = true,
            ValidAudience = options.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = options.ClockSkew,
            NameClaimType = NameClaim,
            RoleClaimType = RoleClaim,
            IssuerSigningKey = string.IsNullOrWhiteSpace(options.SigningKey)
                ? null
                : new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey))
        };
    }
}