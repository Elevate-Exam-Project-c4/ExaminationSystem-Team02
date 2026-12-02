using exam_system.Features.Questions.GetQuestionDetails.Queries;
using FluentValidation;

namespace exam_system.Features.Questions.GetQuestionDetails.Validators
{
    public class GetQuestionDetailsQueryValidator : AbstractValidator<GetQuestionDetailsQuery>
    {
        public GetQuestionDetailsQueryValidator()
        {
            RuleFor(x => x.Id)
            .NotEmpty()
            .WithErrorCode("Question.InvalidId")
            .WithMessage("Question ID must not be empty.");
        }
    }
}
