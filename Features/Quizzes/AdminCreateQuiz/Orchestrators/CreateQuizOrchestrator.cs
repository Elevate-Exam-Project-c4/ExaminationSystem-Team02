using exam_system.Common.Messaging;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;

public sealed record CreateQuizOrchestrator(
    Guid DiplomaId,
    string Title,
    string? Instructions,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts)
    : ITransaction<RequestResponse<Guid>>, IQuizSettings;
