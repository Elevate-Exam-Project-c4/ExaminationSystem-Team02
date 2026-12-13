using exam_system.Features.Identity.OTP.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.OTP.Validators;

public sealed class PersistVerificationOtpCommandValidator : AbstractValidator<PersistVerificationOtpCommand>
{
    public PersistVerificationOtpCommandValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("Student id is required to store otp code");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required to store otp code");

        RuleFor(x => x.PlainOtp)
            .NotEmpty().WithMessage("Plain Otp is required to store otp code");
    }
}
