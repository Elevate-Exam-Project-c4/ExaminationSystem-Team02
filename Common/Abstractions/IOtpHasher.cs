namespace exam_system.Common.Abstractions;

public interface IOtpHasher
{
    (string hashedOtp, DateTime expirationTime) Hash(string otp);

    bool Verify(string plainOtp, string hashedOtp);
}
