using exam_system.Features.Diplomas.EnrollDiploma.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Diplomas.EnrollDiploma.Validators
{
    public class EnrollInDiplomaOrchestratorValidator : AbstractValidator<EnrollInDiplomaOrchestrator>
    {
        public EnrollInDiplomaOrchestratorValidator()
        {
            RuleFor(e => e.StudentId).NotEmpty().WithMessage("Student Id is required. ");
            RuleFor(e => e.DiplomaId).NotEmpty().WithMessage("Diploma Id is required. ");
        }
    }
}
