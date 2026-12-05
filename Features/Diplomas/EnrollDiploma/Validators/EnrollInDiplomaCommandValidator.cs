using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using FluentValidation;

namespace exam_system.Features.Diplomas.EnrollDiploma.Validators
{
    public class EnrollInDiplomaCommandValidator : AbstractValidator<EnrollInDiplomaCommand>
    {
        public EnrollInDiplomaCommandValidator()
        {
            RuleFor(e => e.StudentId).NotEmpty().WithMessage("Student Id is required. ");
            RuleFor(e => e.DiplomaId).NotEmpty().WithMessage("Diploma Id is required. ");
        }
    }
}
