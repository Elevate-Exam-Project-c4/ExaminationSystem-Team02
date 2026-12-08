using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Commands;

public sealed record CreateQuizCommand(
    Guid DiplomaId,
    string Title,
    string? Instructions,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts)
    : ICommand<RequestResponse<Guid>>;
