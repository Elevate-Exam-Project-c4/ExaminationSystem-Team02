using FluentValidation;
using exam_system.Features.Quizzes.AdminManageOptions.Commands;

namespace exam_system.Features.Quizzes.AdminManageOptions.Validators
{
    public class UpdateOptionValidator
        : AbstractValidator<UpdateOptionCommand>
    {
        public UpdateOptionValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Option ID is required.");

            RuleFor(x => x.Text)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Option text is required.")
                .Must(text => text.Trim().Length <= 1000)
                .WithMessage(
                    "Option text must not exceed 1000 characters.");
        }
    }
}
