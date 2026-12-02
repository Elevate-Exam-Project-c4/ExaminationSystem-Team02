using exam_system.Common.Enums.Attempt;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries;

/// <summary>The student's single UNEXPIRED in-progress attempt on any quiz, or null.</summary>
public sealed record GetStudentActiveAttemptQuery(Guid StudentId, DateTime AsOf)
    : IRequest<RequestResponse<ActiveAttemptDto?>>;

public sealed class GetStudentActiveAttemptQueryHandler(IGenericRepository<QuizAttempt> attempts)
    : IRequestHandler<GetStudentActiveAttemptQuery, RequestResponse<ActiveAttemptDto?>>
{
    public async Task<RequestResponse<ActiveAttemptDto?>> Handle(
        GetStudentActiveAttemptQuery request,
        CancellationToken cancellationToken)
    {
        var now = request.AsOf;

        var active = await attempts.GetAllAsync()
            .Where(a => a.StudentId == request.StudentId
                        && a.Status == AttemptStatus.InProgress
                        && a.Deadline > now)
            .Select(a => new ActiveAttemptDto(a.Id, a.QuizId, a.Deadline))
            .FirstOrDefaultAsync(cancellationToken);

        return RequestResponse<ActiveAttemptDto?>.Ok(active);
    }
}
