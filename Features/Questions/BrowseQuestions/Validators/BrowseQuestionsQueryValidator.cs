using exam_system.Features.Questions.BrowseQuestions.Queries;
using FluentValidation;

namespace exam_system.Features.Questions.BrowseQuestions.Validators
{
    public class BrowseQuestionsQueryValidator : AbstractValidator<BrowseQuestionsQuery>
    {
        public BrowseQuestionsQueryValidator()
        {
            RuleFor(x => x.PageIndex)
            .GreaterThanOrEqualTo(1)
            .WithErrorCode("Question.InvalidPageIndex")
            .WithMessage("Page index must be at least 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithErrorCode("Question.InvalidPageSize")
                .WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x)
                .Must(x =>
                    ((long)x.PageIndex - 1) * x.PageSize
                        <= int.MaxValue)
                .WithErrorCode("Question.InvalidPagination")
                .WithMessage("Pagination offset is too large.");

            RuleFor(x => x.Search)
                .MaximumLength(2000)
                .WithErrorCode("Question.SearchTooLong")
                .WithMessage(
                    "Search must not exceed 2000 characters.");
        }
    }
}
