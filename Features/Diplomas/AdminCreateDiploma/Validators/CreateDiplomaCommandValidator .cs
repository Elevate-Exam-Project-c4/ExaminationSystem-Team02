using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Validators
{
    public class CreateDiplomaCommandValidator : AbstractValidator<CreateDiplomaCommand>
    {
        public CreateDiplomaCommandValidator()
        {
            RuleFor(d => d.Title)
                .NotEmpty()
                .WithMessage("Title is Required.")
                .Length(3, 200)
                .WithMessage("Title must be between 3 and 200 characters.");

            RuleFor(d => d.Description)
                .MaximumLength(1000)
                .WithMessage("Description lenght must not exceed 1000 characters. ");
        }
    }
}
