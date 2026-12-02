using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Questions;
using exam_system.Features.Questions.GetQuestionDetails.DTOs;
using exam_system.Features.Questions.GetQuestionDetails.Queries;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Questions.GetQuestionDetails.Handlers
{
    public class GetQuestionDetailsQueryHandler : IRequestHandler<GetQuestionDetailsQuery, RequestResponse<GetQuestionDetailsDto>>
    {
        private readonly IGenericRepository<Question> _repository;
        public GetQuestionDetailsQueryHandler(IGenericRepository<Question> repository)
        {
            _repository = repository;
        }
        public async Task<RequestResponse<GetQuestionDetailsDto>> Handle(GetQuestionDetailsQuery request, CancellationToken cancellationToken)
        {
            // This why i use IgnoreQueryFilters
            // 1-Include historical attempts, even if soft-deleted,
            // 2-when evaluating question locking eligibility.
            // 3-Active question, quiz and relationship filters
            // 4-are explicitly reapplied.
            var question = await _repository
            .GetAllAsync(cancellationToken: cancellationToken)
            .IgnoreQueryFilters()
            .Where(q => q.Id == request.Id && !q.IsDeleted)
            .Select(q => new
            {
                q.Id,
                q.QuestionText,
                q.Explanation,
                q.CreatedAt,
                q.UpdatedAt,

                Options = q.QuestionOptions
                    .Where(qo => !qo.IsDeleted && !qo.Option.IsDeleted)
                    .OrderBy(qo => qo.OrderIndex)
                    .ThenBy(qo => qo.OptionId)
                    .Select(qo =>
                        new GetQuestionDetailsOptionDto(
                            qo.OptionId,
                            qo.Option.Text,
                            qo.IsCorrect,
                            qo.OrderIndex)).ToList(),

                Quizzes = q.QuizQuestions
                    .Where(qq => !qq.IsDeleted && !qq.Quiz.IsDeleted)
                    .Select(qq => new
                    {
                        qq.Quiz.Id,
                        qq.Quiz.Title,
                        qq.Quiz.Status,
                        HasAttempts = qq.Quiz.QuizAttempts.Any()
                    }).ToList()
            }).SingleOrDefaultAsync(cancellationToken);

            if (question is null)
            {
                return RequestResponse<GetQuestionDetailsDto>.Fail(Error.NotFound("Question.NotFound", "Question was not found."));
            }

            var isReady = question.Options.Count >= 2 &&
                question.Options.All(o => !string.IsNullOrWhiteSpace(o.Text)) &&
                question.Options
                    .Select(o => o.Id)
                    .Distinct()
                    .Count() == question.Options.Count &&
                question.Options
                    .Select(o => o.Text.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() == question.Options.Count &&
                question.Options
                    .Count(o => o.IsCorrect) == 1;
            var isLocked = question.Quizzes.Any(q =>
                q.Status == QuizStatus.Published ||
                q.HasAttempts);

            var result = new GetQuestionDetailsDto(
                question.Id,
                question.QuestionText,
                question.Explanation,
                question.CreatedAt,
                question.UpdatedAt,
                question.Options.Count,
                question.Quizzes.Count,
                isReady,
                isLocked,
                question.Options,
                question.Quizzes.Select(q =>
                    new GetQuestionDetailsQuizDto(
                        q.Id,
                        q.Title,
                        q.Status.ToString().ToLowerInvariant(),
                        q.HasAttempts)).ToList()
            );

            return RequestResponse<GetQuestionDetailsDto>.Ok(result);
        }
    }
}
