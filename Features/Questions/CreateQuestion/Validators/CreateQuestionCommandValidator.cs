using exam_system.Features.Questions.CreateQuestion.Commands;
using FluentValidation;

namespace exam_system.Features.Questions.CreateQuestion.Validators
{
    public class CreateQuestionCommandValidator: AbstractValidator<CreateQuestionCommand>
    {
        public CreateQuestionCommandValidator()
        {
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
