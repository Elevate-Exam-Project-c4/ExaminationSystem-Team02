using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Queries;

public sealed class EnsureQuizTitleIsAvailableForUpdateQueryHandler(
    IGenericRepository<Quiz> quizRepository)
    : IQueryHandler<EnsureQuizTitleIsAvailableForUpdateQuery, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        EnsureQuizTitleIsAvailableForUpdateQuery request,
        CancellationToken cancellationToken)
    {
        var title = request.Title.Trim();
        var exists = await quizRepository.GetAllAsync()
            .AnyAsync(q => q.DiplomaId == request.DiplomaId
                && q.Id != request.QuizId
                && q.Title.ToLower() == title.ToLower()
                && !q.IsDeleted,
                cancellationToken);

        return exists
            ? RequestResponse.Fail(Error.Conflict(
                "Quiz.TitleAlreadyExists",
                "A quiz with this title already exists in this diploma.",
                "Title"))
            : RequestResponse.Ok();
    }
}
