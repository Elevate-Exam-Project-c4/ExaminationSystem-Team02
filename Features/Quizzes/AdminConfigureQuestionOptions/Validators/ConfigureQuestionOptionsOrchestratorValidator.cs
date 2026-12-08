using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Validators
{
    public sealed class ConfigureQuestionOptionsOrchestratorValidator
        : AbstractValidator<ConfigureQuestionOptionsOrchestrator>
    {
        public ConfigureQuestionOptionsOrchestratorValidator()
        {
            RuleFor(x => x.QuestionId)
                .NotEmpty()
                .WithMessage("Question ID is required.");

            RuleFor(x => x.Options)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("Options are required.")

                .Must(options => options.Count >= 2)
                .WithMessage("At least two options are required.")

                .Must(options => options.All(o => o != null))
                .WithMessage("Options cannot contain null items.")

                .Must(options =>
                    options.Select(o => o.OptionId)
                        .Distinct().Count() == options.Count)
                .WithMessage("Duplicate options are not allowed.")

                .Must(options =>
                    options.Select(o => o.OrderIndex)
                        .Distinct().Count() == options.Count)
                .WithMessage("Duplicate order indexes are not allowed.")

                .Must(options =>
                    options.Count(o => o.IsCorrect) == 1)
                .WithMessage("Exactly one correct option is required.");

            When(x => x.Options != null, () =>
            {
                RuleForEach(x => x.Options)
                    .Where(option => option != null)
                    .ChildRules(option =>
                    {
                        option.RuleFor(x => x.OptionId)
                            .NotEmpty()
                            .WithMessage("Option ID is required.");

                        option.RuleFor(x => x.OrderIndex)
                            .GreaterThanOrEqualTo(0)
                            .WithMessage("Order index cannot be negative.");
                    });
            });
        }
    }
}