using exam_system.Features.Quizzes.AdminDeleteQuiz.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Validators;

public sealed class DeleteQuizOrchestratorValidator
    : AbstractValidator<DeleteQuizOrchestrator>
{
    public DeleteQuizOrchestratorValidator()
    {
        RuleFor(x => x.QuizId)
            .NotEmpty()
            .WithErrorCode("Quiz.IdRequired")
            .WithMessage("Quiz ID is required.");
    }
}