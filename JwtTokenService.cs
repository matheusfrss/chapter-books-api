using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Chapter.Application.Auth;
using Microsoft.IdentityModel.Tokens;

namespace Chapter.Api.Security;

public sealed class JwtTokenService(string signingKey, string issuer, string audience) : ITokenService
{
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(60);

    public AuthResponse CreateToken(TokenUser user)
    {
        var now = DateTimeOffset.UtcNow;
        var expires = now.Add(TokenLifetime);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User")
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            notBefore: now.UtcDateTime,
            expires: expires.UtcDateTime,
            signingCredentials: credentials);

        return new AuthResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            "Bearer",
            expires,
            user.Email,
            user.IsAdmin ? "Admin" : "User");
    }
}
