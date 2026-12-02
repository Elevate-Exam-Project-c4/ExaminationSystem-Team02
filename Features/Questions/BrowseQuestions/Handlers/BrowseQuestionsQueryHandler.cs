using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Questions;
using exam_system.Features.Questions.BrowseQuestions.DTOs;
using exam_system.Features.Questions.BrowseQuestions.Queries;
using exam_system.Features.Shared.Pagination;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Questions.BrowseQuestions.Handlers
{
    public class BrowseQuestionsQueryHandler : IRequestHandler<BrowseQuestionsQuery, RequestResponse<PaginatedResult<BrowseQuestionsDto>>>
    {
        private readonly IGenericRepository<Question> _repository;
        public BrowseQuestionsQueryHandler(IGenericRepository<Question> repository)
        {
            _repository = repository;
        }
        public async Task<RequestResponse<PaginatedResult<BrowseQuestionsDto>>> Handle(BrowseQuestionsQuery request, CancellationToken cancellationToken)
        {
            // This why i use IgnoreQueryFilters
            // 1-Include historical attempts, even if soft-deleted,
            // 2-when evaluating question locking eligibility.
            // 3-Active question, quiz and relationship filters
            // 4-are explicitly reapplied.
            var query = _repository.GetAll()
                    .AsNoTracking()
                    .IgnoreQueryFilters()
                    .Where(q => !q.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(q => q.QuestionText.Contains(search));
            }
            var totalCount = await query.CountAsync(cancellationToken);
            var questions = await query
            .OrderByDescending(q => q.CreatedAt)
            .ThenBy(q => q.Id)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(q => new
            {
                q.Id,
                q.QuestionText,
                Options = q.QuestionOptions
                    .Where(qo => !qo.IsDeleted && !qo.Option.IsDeleted)
                    .Select(qo => new
                    {
                        qo.OptionId,
                        qo.Option.Text,
                        qo.IsCorrect
                    }).ToList(),
                QuizUsageCount = q.QuizQuestions.Count(qq => !qq.IsDeleted && !qq.Quiz.IsDeleted),
                IsLocked = q.QuizQuestions.Any(qq => !qq.IsDeleted && !qq.Quiz.IsDeleted &&
                    (
                        qq.Quiz.Status == QuizStatus.Published || qq.Quiz.QuizAttempts.Any()
                    ))
            }).ToListAsync(cancellationToken);

            var items = questions.Select(q =>
            new BrowseQuestionsDto(
                q.Id,
                q.QuestionText,
                q.Options.Count,
                q.QuizUsageCount,
                IsReady:
                    q.Options.Count >= 2 &&
                    q.Options.All(o => !string.IsNullOrWhiteSpace(o.Text)) && q.Options.Select(o => o.OptionId)
                        .Distinct().Count() == q.Options.Count &&
                    q.Options.Select(o => o.Text.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .Count() == q.Options.Count && q.Options.Count(o => o.IsCorrect) == 1,
                IsLocked: q.IsLocked
            )).ToList();

            var result = new PaginatedResult<BrowseQuestionsDto>
            {
                Items = items,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };

            return RequestResponse<PaginatedResult<BrowseQuestionsDto>>.Ok(result);
        }
    }
}
