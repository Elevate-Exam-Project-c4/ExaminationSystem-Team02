using FluentValidation;
using exam_system.Features.Quizzes.AdminManageOptions.Commands;

namespace exam_system.Features.Quizzes.AdminManageOptions.Validators
{
    public class DeleteOptionValidator
        : AbstractValidator<DeleteOptionCommand>
    {
        public DeleteOptionValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Option ID is required.");
        }
    }
}
