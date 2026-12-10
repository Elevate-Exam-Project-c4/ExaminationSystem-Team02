using exam_system.Features.Identity.Register.Orchestrators;
using exam_system.Features.Shared.Validation;
using FluentValidation;

namespace exam_system.Features.Identity.Register.Validators;

public class RegisterStudentWorkflowValidator : AbstractValidator<RegisterStudentOuterOrchestrator>
{
    public RegisterStudentWorkflowValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full Name is required")
            .MinimumLength(2).WithMessage("Full Name is between 2 to 100 characters")
            .MaximumLength(100).WithMessage("Full Name is between 2 to 100 characters");


        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email should be valid format");

        RuleFor(x => x.Password)
            .ApplyPasswordRules();
    }
}
