using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Orchestrators;

public sealed record UpdateQuizOrchestrator(
    Guid DiplomaId,
    Guid QuizId,
    string Title,
    string? Instructions,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts)
    : ITransaction<RequestResponse<Guid>>, IQuizSettings;
