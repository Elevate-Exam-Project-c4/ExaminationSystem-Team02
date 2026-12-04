using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Dtos;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Validators;

public sealed class UpdateQuizCommandValidator : AbstractValidator<UpdateQuizCommand>
{
    public UpdateQuizCommandValidator()
    {
        RuleFor(x => x.UpdatedQuizSettingsRequestDto)
            .SetValidator(new UpdatedQuizSettingsRequestDtoValidator());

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
