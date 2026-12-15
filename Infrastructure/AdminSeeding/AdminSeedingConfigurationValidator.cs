using exam_system.Features.Shared.Validation;
using FluentValidation;

namespace exam_system.Infrastructure.AdminSeeding;

public sealed class AdminSeedingConfigurationValidator : AbstractValidator<AdminSeedingOptions>
{
    public AdminSeedingConfigurationValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Admin Name is required.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Admin Email is required to start up.")
            .EmailAddress().WithMessage("Amdin Email should be correct email format.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Admin passowrd is required to start up.")
            .ApplyPasswordRules();
    }
}
