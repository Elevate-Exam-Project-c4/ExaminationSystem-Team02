using exam_system.Common.Enums.Quiz;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;

public sealed record DiplomaDetailDto(
    Guid Id,
    string Title,
    string? Description,
    bool IsEnrolled,
    IReadOnlyList<DiplomaDetailQuizDto> Quizzes);

/// <summary>
/// Deliberately carries NO question or option content: that is only served after Start.
/// </summary>
public sealed record DiplomaDetailQuizDto(
    Guid Id,
    string Title,
    string? Instructions,
    int QuestionCount,
    DateTime StartDate,
    DateTime EndDate,
    int DurationMinutes,
    decimal PassScore,
    decimal? BestScore,
    int? MaxAttempts,
    int AttemptsUsed,
    int? RemainingAttempts,
    QuizAvailability Availability,
    bool CanStart,
    bool CanResume,
    Guid? ActiveAttemptId,
    DateTime? ActiveAttemptDeadline,
    StartBlockedReason StartBlockedReason);
