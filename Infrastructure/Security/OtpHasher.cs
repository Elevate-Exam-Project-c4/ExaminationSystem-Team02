using exam_system.Common.Abstractions;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace exam_system.Infrastructure.Security;

public class OtpHasher(IOptions<OtpOptions> optionsObject) : IOtpHasher
{
    private readonly OtpOptions _options = optionsObject.Value;

    public (string hashedOtp, DateTime expirationTime) Hash(Guid userId, string email, string otp)
    {
        var message = $"{userId}:{email}:{otp}";

        byte[] secretKey = Encoding.UTF8.GetBytes(_options.SecretKey);
        var hash = HMACSHA256.HashData(
            secretKey,
            Encoding.UTF8.GetBytes(message));

        return (Convert.ToBase64String(hash), DateTime.UtcNow.AddMinutes(_options.ExpirationMinutes));
    }

    public bool Verify(Guid userId, string email, string plainOtp, string hashedOtp)
    {
        var expectedHash = Convert.FromBase64String(
            Hash(userId, email, plainOtp).hashedOtp);

        var actualHash = Convert.FromBase64String(hashedOtp);

        return CryptographicOperations.FixedTimeEquals(
            expectedHash,
            actualHash);
    }
}
