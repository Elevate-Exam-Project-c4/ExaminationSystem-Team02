namespace exam_system.Common.Abstractions;

public interface IOtpHasher
{
    (string hashedOtp, DateTime expirationTime) Hash(Guid userId, string email, string otp);

    bool Verify(Guid userId, string email, string plainOtp, string hashedOtp);
}
