using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Queries;

public sealed class EnsureQuizExistsQueryHandler(IGenericRepository<Quiz> quizRepository)
    : IQueryHandler<EnsureQuizExistsQuery, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        EnsureQuizExistsQuery request,
        CancellationToken cancellationToken)
    {
        var exists = await quizRepository.GetAll()
            .AnyAsync(q => q.Id == request.QuizId
                && q.DiplomaId == request.DiplomaId
                && !q.IsDeleted
                && !q.Diploma.IsDeleted,
                cancellationToken);

        return exists
            ? RequestResponse.Ok()
            : RequestResponse.Fail(
                Error.NotFound("Quiz.NotFound", "Quiz was not found in this diploma."));
    }
}
