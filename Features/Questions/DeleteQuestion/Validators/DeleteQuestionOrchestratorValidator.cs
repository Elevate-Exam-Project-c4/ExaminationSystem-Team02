using exam_system.Features.Questions.DeleteQuestion.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Questions.DeleteQuestion.Validators
{
    public class DeleteQuestionOrchestratorValidator : AbstractValidator<DeleteQuestionOrchestrator>
    {
        public DeleteQuestionOrchestratorValidator()
        {
            RuleFor(x => x.QuestionId)
           .NotEmpty()
           .WithErrorCode("Question.InvalidId")
           .WithMessage("Question ID must not be empty.");
        }
    }
}
