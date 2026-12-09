
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Validators;

public sealed class PublishQuizCommandValidator
    : AbstractValidator<UpdateQuizPublishedCommand>
{
    public PublishQuizCommandValidator()
    {

        RuleFor(command => command.quizId)
            .NotEmpty()
            .WithErrorCode("Quiz.InvalidId")
            .WithMessage("Quiz Id is required.");


    }

}
