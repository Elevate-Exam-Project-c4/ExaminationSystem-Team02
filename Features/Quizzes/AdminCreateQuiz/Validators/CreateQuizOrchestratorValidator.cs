using exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;
using exam_system.Features.Quizzes.Shared.Validators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Validators;

public sealed class CreateQuizOrchestratorValidator
    : QuizSettingsValidator<CreateQuizOrchestrator>
{
    public CreateQuizOrchestratorValidator()
    {
        RuleFor(x => x.DiplomaId)
            .NotEmpty()
            .WithErrorCode("Diploma.InvalidId")
            .WithMessage("Diploma ID is required.");
    }
}
