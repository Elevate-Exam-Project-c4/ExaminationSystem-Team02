namespace exam_system.Common.Abstractions
{
    public interface IJwtService
    {
        (string token, DateTimeOffset expiresAt) GenerateAccessToken(
            Guid userId, 
            string userEmail, 
            string userRole);

        (string value, DateTimeOffset expiresAt) GenerateRefreshToken();

        string HashRefreshToken(string refreshToken);
    }
}
