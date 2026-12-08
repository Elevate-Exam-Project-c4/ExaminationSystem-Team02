using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Queries;

public sealed class EnsureQuizSettingsCanBeUpdatedQueryHandler(
    IGenericRepository<Quiz> quizRepository)
    : IQueryHandler<EnsureQuizSettingsCanBeUpdatedQuery, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        EnsureQuizSettingsCanBeUpdatedQuery request,
        CancellationToken cancellationToken)
    {
        var quiz = await quizRepository.GetAllAsync()
            .IgnoreQueryFilters()
            .Where(q => q.Id == request.QuizId)
            .Select(q => new
            {
                q.IsDeleted,
                q.StartDate,
                q.EndDate,
                q.DurationMinutes,
                q.PassScore,
                q.MaxAttempts,
                HasAttempts = q.QuizAttempts.Any()
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (quiz is null || quiz.IsDeleted)
        {
            return RequestResponse.Fail(
                Error.NotFound("Quiz.NotFound", "Quiz was not found."));
        }

        var startUtc = request.StartDate.ToUniversalTime();
        var endUtc = request.EndDate.ToUniversalTime();
        var lockedSettingsChanged =
            quiz.StartDate != startUtc ||
            quiz.EndDate != endUtc ||
            quiz.DurationMinutes != request.DurationMinutes ||
            quiz.PassScore != request.PassScore ||
            quiz.MaxAttempts != request.MaxAttempts;

        if (quiz.HasAttempts && lockedSettingsChanged)
        {
            return RequestResponse.Fail(
                Error.Conflict(
                    "Quiz.SettingsLocked",
                    "Quiz assessment settings cannot be modified after the first attempt."));
        }

        return RequestResponse.Ok();
    }
}
