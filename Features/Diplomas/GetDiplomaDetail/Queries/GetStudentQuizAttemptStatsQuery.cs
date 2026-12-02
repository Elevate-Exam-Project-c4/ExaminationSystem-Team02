using exam_system.Common.Enums.Attempt;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries;

public sealed record GetStudentQuizAttemptStatsQuery(Guid StudentId, IReadOnlyList<Guid> QuizIds)
    : IRequest<RequestResponse<IReadOnlyList<StudentQuizAttemptStatsDto>>>;

public sealed class GetStudentQuizAttemptStatsQueryHandler(IGenericRepository<QuizAttempt> attempts)
    : IRequestHandler<GetStudentQuizAttemptStatsQuery, RequestResponse<IReadOnlyList<StudentQuizAttemptStatsDto>>>
{
    public async Task<RequestResponse<IReadOnlyList<StudentQuizAttemptStatsDto>>> Handle(
        GetStudentQuizAttemptStatsQuery request,
        CancellationToken cancellationToken)
    {
        var quizIds = request.QuizIds.ToList();

        var stats = await attempts.GetAllAsync()
            .Where(a => a.StudentId == request.StudentId && quizIds.Contains(a.QuizId))
            .GroupBy(a => a.QuizId)
            .Select(g => new StudentQuizAttemptStatsDto(
                g.Key,
                g.Count(),
                g.Max(a => a.Status != AttemptStatus.InProgress ? a.Score : null)))
            .ToListAsync(cancellationToken);

        return RequestResponse<IReadOnlyList<StudentQuizAttemptStatsDto>>.Ok(stats);
    }
}
