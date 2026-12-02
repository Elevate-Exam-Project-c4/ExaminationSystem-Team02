namespace exam_system.Common.Abstractions;

public interface IEmailOtpVerificationService 
{
    Task SendOtpAsync(
        string email,
        string otp,
        CancellationToken cancellationToken);
}
