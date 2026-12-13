using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Emails;

/// <inheritdoc />
public sealed class EmailVerificationTokenService(
    IOptions<EmailVerificationOptions> verificationOptions)
    : IEmailVerificationTokenService
{
    private const string Purpose = "email-confirmation";

    private readonly EmailVerificationOptions _options = verificationOptions.Value;

    /// <inheritdoc />
    public EmailVerificationLink CreateLink(
        Guid userId,
        string email,
        DateTimeOffset currentTime)
    {
        var expiresAt = currentTime.Add(_options.TokenLifetime);
        var expiresAtUnix = expiresAt.ToUnixTimeSeconds();
        var userKey = userId.ToString("N");

        var token = $"{userKey}.{expiresAtUnix}.{Sign(userKey, email, expiresAtUnix)}";

        var separator = _options.VerificationUrl.Contains('?') ? '&' : '?';
        var link = $"{_options.VerificationUrl.TrimEnd('/')}{separator}token={token}";

        return new EmailVerificationLink(link, expiresAt);
    }

    /// <inheritdoc />
    public Guid ReadUserId(string token)
    {
        var parts = Split(token);

        return Guid.TryParseExact(parts[0], "N", out var userId)
            ? userId
            : throw new BadRequestException("Verification token is invalid.");
    }

    /// <inheritdoc />
    public void Validate(
        string token,
        string currentEmail,
        DateTimeOffset currentTime)
    {
        var parts = Split(token);

        if (!long.TryParse(parts[1], out var expiresAtUnix))
        {
            throw new BadRequestException("Verification token is invalid.");
        }

        var expected = Sign(parts[0], currentEmail, expiresAtUnix);

        if (!CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(parts[2]),
                Encoding.UTF8.GetBytes(expected)))
        {
            throw new BadRequestException("Verification token is invalid.");
        }

        if (DateTimeOffset.FromUnixTimeSeconds(expiresAtUnix) <= currentTime)
        {
            throw new GoneException("Email verification link has expired.");
        }
    }

    private static string[] Split(string token)
    {
        var parts = token?.Split('.') ?? [];

        return parts.Length == 3
            ? parts
            : throw new BadRequestException("Verification token is invalid.");
    }

    private string Sign(string userKey, string email, long expiresAtUnix)
    {
        var key = Encoding.UTF8.GetBytes(_options.SigningSecret);
        var data = Encoding.UTF8.GetBytes($"{Purpose}|{userKey}|{email.ToLowerInvariant()}|{expiresAtUnix}");

        return Convert.ToBase64String(HMACSHA256.HashData(key, data))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}