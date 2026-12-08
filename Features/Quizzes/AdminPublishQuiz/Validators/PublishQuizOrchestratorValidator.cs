using exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Validators
{
    public sealed class PublishQuizOrchestratorValidator
      : AbstractValidator<PublishQuizOrchestrator>
    {
        public PublishQuizOrchestratorValidator()
        {
            RuleFor(orchestrator => orchestrator.QuizId)
                .NotEmpty()
                .WithErrorCode("Quiz.InvalidId")
                .WithMessage("Quiz Id is required.");
        }
    }

}
