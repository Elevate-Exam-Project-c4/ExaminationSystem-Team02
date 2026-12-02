using exam_system.Features.Questions.UpdateQuestion.Commands;
using FluentValidation;

namespace exam_system.Features.Questions.UpdateQuestion.Validators
{
    public class UpdateQuestionCommandValidator : AbstractValidator<UpdateQuestionCommand>
    {
        public UpdateQuestionCommandValidator()
        {
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode("Question.InvalidId")
            .WithMessage("Question ID must not be empty.");

            RuleFor(x => x.QuestionText)
                .NotEmpty()
                .WithErrorCode("Question.TextRequired")
                .WithMessage("Question text is required.")

                .MaximumLength(2000)
                .WithErrorCode("Question.TextTooLong")
                .WithMessage(
                    "Question text must not exceed 2000 characters.");

            RuleFor(x => x.Explanation)
                .MaximumLength(2000)
                .WithErrorCode("Question.ExplanationTooLong")
                .WithMessage(
                    "Explanation must not exceed 2000 characters.");
        }
    }
}
