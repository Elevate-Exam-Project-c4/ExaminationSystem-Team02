using exam_system.Common.Messaging;
using exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;

public sealed record UpdateQuizCommand(
    Guid DiplomaId,
    Guid QuizId,
    string Title,
    string? Instructions,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts)
    : ICommand<RequestResponse<Guid>>;
