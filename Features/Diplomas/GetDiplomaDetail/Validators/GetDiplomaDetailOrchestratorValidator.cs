using exam_system.Features.Diplomas.GetDiplomaDetail.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Validators;

public sealed class GetDiplomaDetailOrchestratorValidator : AbstractValidator<GetDiplomaDetailOrchestrator>
{
    public GetDiplomaDetailOrchestratorValidator()
    {
        RuleFor(x => x.DiplomaId)
            .NotEmpty()
            .WithErrorCode("Diploma.InvalidId")
            .WithMessage("Diploma ID must not be empty.");

        RuleFor(x => x.StudentId)
            .NotEmpty()
            .WithErrorCode("Student.InvalidId")
            .WithMessage("Student ID must not be empty.");
    }
}
