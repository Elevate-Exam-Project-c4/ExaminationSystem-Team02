using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Questions;
using exam_system.Features.Questions.GetQuestionModificationState.DTOs;
using exam_system.Features.Questions.GetQuestionModificationState.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Questions.GetQuestionModificationState.Handlers
{
    public class GetQuestionModificationStateQueryHandler : IRequestHandler<GetQuestionModificationStateQuery, RequestResponse<GetQuestionModificationStateDto>>
    {
        private readonly IGenericRepository<Question> _repository;
        public GetQuestionModificationStateQueryHandler(IGenericRepository<Question> repository)
        {
            _repository = repository;
        }
        public async Task<RequestResponse<GetQuestionModificationStateDto>> Handle(GetQuestionModificationStateQuery request, CancellationToken cancellationToken)
        {
            // This why i use IgnoreQueryFilters
            // 1-Include historical attempts, even if soft-deleted,
            // 2-when evaluating question locking eligibility.
            // 3-Active question, quiz and relationship filters
            // 4-are explicitly reapplied.
            var state = await _repository
            .GetAllAsync(cancellationToken: cancellationToken)
            .IgnoreQueryFilters()
            .Where(q => q.Id == request.QuestionId && !q.IsDeleted)
            .Select(q => new GetQuestionModificationStateDto(
                q.QuizQuestions.Any(qq =>
                    !qq.IsDeleted &&
                    !qq.Quiz.IsDeleted &&
                    qq.Quiz.Status == QuizStatus.Published),

                q.QuizQuestions.Any(qq =>
                    !qq.IsDeleted &&
                    !qq.Quiz.IsDeleted &&
                    qq.Quiz.QuizAttempts.Any())
            )).SingleOrDefaultAsync(cancellationToken);

            if (state is null)
            {
                return RequestResponse<GetQuestionModificationStateDto>.Fail(Error.NotFound("Question.NotFound", "Question was not found."));
            }

            return RequestResponse<GetQuestionModificationStateDto>.Ok(state);
        }
    }
}
