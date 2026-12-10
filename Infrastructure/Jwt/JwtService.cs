using exam_system.Common.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace exam_system.Infrastructure.Jwt;

public sealed class JwtService(
    IOptions<JwtOptions> jwtOptions,
    TimeProvider timeProvider) : IJwtService
{
    private readonly JwtOptions _jwt = jwtOptions.Value;
    public (string token, DateTimeOffset expiresAt) GenerateAccessToken(
        Guid userId, 
        string userEmail, 
        string userRole)
    {
        var expiresAt = timeProvider.GetUtcNow().AddMinutes(_jwt.ExpiryMinutes);

        var claims = new List<Claim>
        {
            new (JwtRegisteredClaimNames.Sub, userId.ToString()),
            new (JwtRegisteredClaimNames.Email, userEmail),
            new (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new ("role", userRole)

        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt.UtcDateTime,
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)),
                SecurityAlgorithms.HmacSha256)
        };

        var tokenHandler = new JsonWebTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return (token, expiresAt);
    }

    public (string value, DateTimeOffset expiresAt) GenerateRefreshToken()
    {
        byte[] randomGeneratedBytes = RandomNumberGenerator.GetBytes(64);
        string refreshToken = Convert.ToBase64String(randomGeneratedBytes);
        DateTimeOffset expiresAt = timeProvider.GetUtcNow().AddDays(_jwt.RefreshTokenExpiryDays);
        return (refreshToken, expiresAt); // this sent to the client
    }

    public string HashRefreshToken(string refreshToken)
    {
        byte[] tokenBytes = Convert.FromBase64String(refreshToken);
        var hashedTokenBytes = SHA256.HashData(tokenBytes);
        return Convert.ToBase64String(hashedTokenBytes); // => saved in the database
    }
}
