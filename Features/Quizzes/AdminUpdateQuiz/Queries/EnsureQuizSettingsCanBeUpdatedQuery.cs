using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Queries;

public sealed record EnsureQuizSettingsCanBeUpdatedQuery(
    Guid QuizId,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts)
    : IQuery<RequestResponse>;
