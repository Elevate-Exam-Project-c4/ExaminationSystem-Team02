using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries;

/// <summary>Published, non-deleted quizzes only (drafts excluded). Closed quizzes are kept.</summary>
public sealed record GetPublishedQuizzesByDiplomaQuery(Guid DiplomaId)
    : IRequest<RequestResponse<IReadOnlyList<PublishedQuizDto>>>;

public sealed class GetPublishedQuizzesByDiplomaQueryHandler(IGenericRepository<Quiz> quizzes)
    : IRequestHandler<GetPublishedQuizzesByDiplomaQuery, RequestResponse<IReadOnlyList<PublishedQuizDto>>>
{
    public async Task<RequestResponse<IReadOnlyList<PublishedQuizDto>>> Handle(
        GetPublishedQuizzesByDiplomaQuery request,
        CancellationToken cancellationToken)
    {
        var items = await quizzes.GetAllAsync()
            .Where(q => q.DiplomaId == request.DiplomaId && q.Status == QuizStatus.Published)
            .OrderBy(q => q.StartDate).ThenBy(q => q.Title).ThenBy(q => q.Id)
            .Select(q => new PublishedQuizDto(
                q.Id,
                q.Title,
                q.Instructions,
                q.StartDate,
                q.EndDate,
                q.DurationMinutes,
                q.PassScore,
                q.MaxAttempts))
            .ToListAsync(cancellationToken);

        return RequestResponse<IReadOnlyList<PublishedQuizDto>>.Ok(items);
    }
}
