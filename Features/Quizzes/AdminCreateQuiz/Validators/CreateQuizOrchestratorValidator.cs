using exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Validators;

public sealed class CreateQuizOrchestratorValidator : AbstractValidator<CreateQuizOrchestrator>
{
    public CreateQuizOrchestratorValidator()
    {
        RuleFor(x => x.Settings)
            .SetValidator(new QuizSettingsRequestDtoValidator());

        RuleFor(x => x.DiplomaId)
            .NotEmpty()
            .WithErrorCode("Diploma.InvalidId")
            .WithMessage("Diploma ID is required.");
    }
}
