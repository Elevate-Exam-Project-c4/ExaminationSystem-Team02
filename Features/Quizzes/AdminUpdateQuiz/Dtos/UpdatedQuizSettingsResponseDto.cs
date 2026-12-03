namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Dtos;

public sealed record UpdatedQuizSettingsResponseDto(
    Guid Id,
    Guid DiplomaId,
    string Title,
    string? Instructions,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts,
    string Status);
