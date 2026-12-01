using FluentValidation;
using exam_system.Features.Quizzes.AdminManageOptions.Queries;

namespace exam_system.Features.Quizzes.AdminManageOptions.Validators
{
    public class BrowseOptionsValidator
        : AbstractValidator<BrowseOptionsQuery>
    {
        public BrowseOptionsValidator()
        {
            RuleFor(x => x.PageIndex)
                .GreaterThanOrEqualTo(1)
                .WithMessage("Page index must be at least 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.Search)
                .MaximumLength(1000)
                .WithMessage("Search text must not exceed 1000 characters.");

            RuleFor(x => x)
                .Must(x => ((long)x.PageIndex - 1) * x.PageSize
                    <= int.MaxValue)
                .WithMessage("The requested page is too large.");
        }
    }
}
