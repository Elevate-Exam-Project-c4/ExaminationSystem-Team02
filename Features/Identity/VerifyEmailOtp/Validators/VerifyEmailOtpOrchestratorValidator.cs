using exam_system.Features.Identity.VerifyEmailOtp.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Identity.VerifyEmailOtp.Validators;

public sealed class VerifyEmailOtpOrchestratorValidator : AbstractValidator<VerifyEmailOtpOrchestrator>
{
    public VerifyEmailOtpOrchestratorValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email should be in right format.");

        RuleFor(x => x.Otp)
            .NotEmpty().WithMessage("Otp code is required.")
            .Matches("^\\d{6}$").WithMessage("Otp code must be exactly 6 numeric digits.");

    }
}
