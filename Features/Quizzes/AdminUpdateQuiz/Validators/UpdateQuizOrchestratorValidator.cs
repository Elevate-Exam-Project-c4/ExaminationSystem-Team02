using exam_system.Features.Quizzes.AdminUpdateQuiz.Orchestrators;
using exam_system.Features.Quizzes.Shared.Validators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Validators;

public sealed class UpdateQuizOrchestratorValidator
    : QuizSettingsValidator<UpdateQuizOrchestrator>
{
    public UpdateQuizOrchestratorValidator()
    {
        RuleFor(x => x.DiplomaId)
            .NotEmpty()
            .WithErrorCode("Diploma.InvalidId")
            .WithMessage("Diploma ID is required.");

        RuleFor(x => x.QuizId)
            .NotEmpty()
            .WithErrorCode("Quiz.InvalidId")
            .WithMessage("Quiz ID is required.");
    }
}
