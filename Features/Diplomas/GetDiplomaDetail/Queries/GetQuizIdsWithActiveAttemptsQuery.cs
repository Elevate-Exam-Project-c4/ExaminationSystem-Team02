using exam_system.Common.Enums.Attempt;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries;

/// <summary>Which of the given quizzes still have unexpired in-progress attempts from ANY student.</summary>
public sealed record GetQuizIdsWithActiveAttemptsQuery(IReadOnlyList<Guid> QuizIds, DateTime AsOf)
    : IRequest<RequestResponse<IReadOnlyList<Guid>>>;

public sealed class GetQuizIdsWithActiveAttemptsQueryHandler(IGenericRepository<QuizAttempt> attempts)
    : IRequestHandler<GetQuizIdsWithActiveAttemptsQuery, RequestResponse<IReadOnlyList<Guid>>>
{
    public async Task<RequestResponse<IReadOnlyList<Guid>>> Handle(
        GetQuizIdsWithActiveAttemptsQuery request,
        CancellationToken cancellationToken)
    {
        var quizIds = request.QuizIds.ToList();
        var now = request.AsOf;

        var ids = await attempts.GetAllAsync()
            .Where(a => quizIds.Contains(a.QuizId)
                        && a.Status == AttemptStatus.InProgress
                        && a.Deadline > now)
            .Select(a => a.QuizId)
            .Distinct()
            .ToListAsync(cancellationToken);

        return RequestResponse<IReadOnlyList<Guid>>.Ok(ids);
    }
}
