namespace exam_system.Features.Identity.VerifyEmailOtp.Dto;

public sealed record ValidOtpCodeOutcomeDto(Guid OtpId, string StudentEmail);