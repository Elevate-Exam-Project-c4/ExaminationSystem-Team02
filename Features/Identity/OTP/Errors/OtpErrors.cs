using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Identity.OTP.Errors;

public class OtpErrors
{

    public static Error InvalidOtp =>
        new("OTP.Invalid", "Invalid OTP code.", ErrorType.Validation);

    public static Error NotFound =>
        new("OTP.NotFound", "OTP code not found.", ErrorType.NotFound);

    public static Error Expired =>
        new("OTP.Expired", "OTP code has expired.", ErrorType.Validation);

    public static Error FailedToSendOtp =>
        new("OTP.SendFailed", "Failed to send OTP code.", ErrorType.Failure);
}
