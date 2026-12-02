using exam_system.Domain.Entities.Questions;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries;

/// <summary>Counts only. No question text or options are ever read here.</summary>
public sealed record GetQuizQuestionCountsQuery(IReadOnlyList<Guid> QuizIds)
    : IRequest<RequestResponse<IReadOnlyList<QuizQuestionCountDto>>>;

public sealed class GetQuizQuestionCountsQueryHandler(IGenericRepository<QuizQuestion> quizQuestions)
    : IRequestHandler<GetQuizQuestionCountsQuery, RequestResponse<IReadOnlyList<QuizQuestionCountDto>>>
{
    public async Task<RequestResponse<IReadOnlyList<QuizQuestionCountDto>>> Handle(
        GetQuizQuestionCountsQuery request,
        CancellationToken cancellationToken)
    {
        var quizIds = request.QuizIds.ToList();

        var counts = await quizQuestions.GetAllAsync()
            .Where(qq => quizIds.Contains(qq.QuizId) && !qq.Question.IsDeleted)
            .GroupBy(qq => qq.QuizId)
            .Select(g => new QuizQuestionCountDto(g.Key, g.Count()))
            .ToListAsync(cancellationToken);

        return RequestResponse<IReadOnlyList<QuizQuestionCountDto>>.Ok(counts);
    }
}
