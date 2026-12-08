using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Validators
{
    public sealed class UpdateQuizUnpublishedCommandValidator
       : AbstractValidator<UpdateQuizUnpublishedCommand>
    {
        public UpdateQuizUnpublishedCommandValidator()
        {
            RuleFor(command => command.QuizId)
                .NotEmpty()
                .WithErrorCode("Quiz.InvalidId")
                .WithMessage("Quiz Id is required.");
        }
    }

}
