
using exam_system.Common.Enums.Attempt;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Queries;

public sealed record HasActiveQuizAttemptsQuery(Guid QuizId)
    : IQuery<RequestResponse<bool>>;

public sealed class HasActiveQuizAttemptsQueryHandler
    : IQueryHandler<HasActiveQuizAttemptsQuery, RequestResponse<bool>>
{
    private readonly IGenericRepository<QuizAttempt> _repository;

    public HasActiveQuizAttemptsQueryHandler(
        IGenericRepository<QuizAttempt> repository)
    {
        _repository = repository;
    }

    public async Task<RequestResponse<bool>> Handle(
        HasActiveQuizAttemptsQuery request,
        CancellationToken cancellationToken)
    {
        var hasActiveAttempt = await _repository.GetAll()
            .IgnoreQueryFilters()
            .AnyAsync(
                attempt =>
                    attempt.QuizId == request.QuizId &&
                    !attempt.IsDeleted &&
                    attempt.Status == AttemptStatus.InProgress,
                cancellationToken);

        return RequestResponse<bool>.Ok(hasActiveAttempt);
    }
}
