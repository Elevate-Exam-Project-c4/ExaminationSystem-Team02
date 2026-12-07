using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Validators
{
    public sealed class ConfigureQuizQuestionsOrchestratorValidator: AbstractValidator<ConfigureQuizQuestionsOrchestrator>
    {
        public ConfigureQuizQuestionsOrchestratorValidator()
        {
            RuleFor(x => x.QuizId)
                .NotEmpty()
                .WithMessage("Quiz ID is required.");

            RuleFor(x => x.Questions)
                .NotNull()
                .WithMessage("Questions collection is required.");

            When(x => x.Questions is not null, () =>
            {
                RuleForEach(x => x.Questions!)
                    .NotNull()
                    .ChildRules(question =>
                    {
                        question.RuleFor(x => x!.QuestionId)
                            .NotEmpty()
                            .WithMessage("Question ID is required.");

                        question.RuleFor(x => x!.OrderIndex)
                            .GreaterThanOrEqualTo(0)
                            .WithMessage(
                                "Order index cannot be negative.");
                    });

                RuleFor(x => x.Questions!)
                    .Must(questions =>
                        questions.Any(q => q is null) ||
                        questions.Select(q => q!.QuestionId)
                            .Distinct().Count() == questions.Count)
                    .WithMessage(
                        "Duplicate question IDs are not allowed.");

                RuleFor(x => x.Questions!)
                    .Must(questions =>
                        questions.Any(q => q is null) ||
                        questions.Select(q => q!.OrderIndex)
                            .Distinct().Count() == questions.Count)
                    .WithMessage(
                        "Duplicate order positions are not allowed.");
            });
        }
    }
}
