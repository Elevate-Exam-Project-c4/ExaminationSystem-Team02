using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Validators
{
    public class UpdateDiplomaCommandValidator : AbstractValidator<UpdateDiplomaCommand>
    {
        public UpdateDiplomaCommandValidator()
        {
            RuleFor(d => d.DiplomaId)
                .NotEmpty()
                .WithMessage("Diploma Id is required. ");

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
