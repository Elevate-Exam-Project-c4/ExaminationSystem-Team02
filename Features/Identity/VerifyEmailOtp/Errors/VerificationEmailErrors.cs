using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Identity.VerifyEmailOtp.Errors;

public class VerificationEmailErrors
{
    public static Error FailedToSendVerificationEmail =>
        new("VerificationEmail.SendFailed", "Failed to send verification email.", ErrorType.Failure);
}
