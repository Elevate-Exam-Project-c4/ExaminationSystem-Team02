using exam_system.Features.Questions.GetQuestionModificationState.Queries;
using FluentValidation;

namespace exam_system.Features.Questions.GetQuestionModificationState.Validators
{
    public class GetQuestionModificationStateQueryValidator : AbstractValidator<GetQuestionModificationStateQuery>
    {
        public GetQuestionModificationStateQueryValidator()
        {
            RuleFor(x => x.QuestionId)
           .NotEmpty()
           .WithErrorCode("Question.InvalidId")
           .WithMessage("Question ID must not be empty.");
        }
    }
}
