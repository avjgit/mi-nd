using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Pulcini.Api.Controllers;

public static class AdminAuthController
{
    public const string TokenIssuer = "Pulcini.Api";
    public const string TokenAudience = "Pulcini.Web";
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(8);

    public static IResult Login(AdminLoginRequest request, IConfiguration configuration, SymmetricSecurityKey signingKey)
    {
        var username = configuration["Admin:Username"];
        var password = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return Results.Problem("Administratora konts nav konfigurēts.", statusCode: StatusCodes.Status503ServiceUnavailable);

        if (string.IsNullOrWhiteSpace(request.Username) || request.Username.Length > 100 ||
            string.IsNullOrEmpty(request.Password) || request.Password.Length > 256 ||
            !Matches(request.Username, username) || !Matches(request.Password, password))
        {
            return Results.Unauthorized();
        }

        var now = DateTime.UtcNow;
        var expiresAt = now.Add(TokenLifetime);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim("preferred_username", username),
            new Claim("roles", "Pulcini.Admin"),
            new Claim("scope", "Activities.Write"),
        };
        var token = new JwtSecurityToken(
            issuer: TokenIssuer,
            audience: TokenAudience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));
        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        return Results.Ok(new AdminLoginResponse(accessToken, username, expiresAt));
    }

    private static bool Matches(string? provided, string expected)
    {
        var providedHash = SHA256.HashData(Encoding.UTF8.GetBytes(provided ?? string.Empty));
        var expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(expected));
        return CryptographicOperations.FixedTimeEquals(providedHash, expectedHash);
    }
}

public sealed record AdminLoginRequest(string? Username, string? Password);
public sealed record AdminLoginResponse(string AccessToken, string Username, DateTime ExpiresAt);
