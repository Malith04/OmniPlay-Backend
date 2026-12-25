using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PlayVerse.Application.Interfaces;
using PlayVerse.Domain.Entities;

namespace PlayVerse.Infrastructure.Security;

public class JwtTokenService(IConfiguration configuration) : ITokenService
{
    public const string DefaultSecret = "OmniPlay-PlayVerse-Super-Secret-Key-Change-In-Production-2026!";

    public string GenerateToken(User user)
    {
        var secret = configuration["Jwt:Key"] ?? DefaultSecret;
        var issuer = configuration["Jwt:Issuer"] ?? "PlayVerse";
        var audience = configuration["Jwt:Audience"] ?? "PlayVerseClient";

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Name, user.DisplayName),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
