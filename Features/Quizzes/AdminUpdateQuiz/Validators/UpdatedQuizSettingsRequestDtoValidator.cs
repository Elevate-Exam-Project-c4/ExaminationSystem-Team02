using exam_system.Features.Quizzes.AdminUpdateQuiz.Dtos;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Validators;

public sealed class UpdatedQuizSettingsRequestDtoValidator
    : AbstractValidator<UpdatedQuizSettingsRequestDto>
{
    public UpdatedQuizSettingsRequestDtoValidator()
    {
        RuleFor(x => x.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithErrorCode("Quiz.TitleRequired")
            .WithMessage("Quiz title is required.")
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .WithErrorCode("Quiz.TitleRequired")
            .WithMessage("Quiz title is required.")
            .Must(title => title.Trim().Length <= 200)
            .WithErrorCode("Quiz.TitleTooLong")
            .WithMessage("Quiz title must not exceed 200 characters.");

        RuleFor(x => x.Instructions)
            .MaximumLength(2000)
            .WithErrorCode("Quiz.InstructionsTooLong")
            .WithMessage("Quiz instructions must not exceed 2000 characters.");

        RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithErrorCode("Quiz.StartDateRequired")
            .WithMessage("Quiz start date is required.");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .WithErrorCode("Quiz.InvalidDateRange")
            .WithMessage("Quiz end date must be after the start date.");

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0)
            .WithErrorCode("Quiz.InvalidDuration")
            .WithMessage("Quiz duration must be greater than zero.");

        RuleFor(x => x.PassScore)
            .InclusiveBetween(0, 100)
            .WithErrorCode("Quiz.InvalidPassScore")
            .WithMessage("Pass score must be between 0 and 100.");

        RuleFor(x => x.MaxAttempts)
            .GreaterThan(0)
            .When(x => x.MaxAttempts.HasValue)
            .WithErrorCode("Quiz.InvalidMaxAttempts")
            .WithMessage("Maximum attempts must be greater than zero.");
    }
}
