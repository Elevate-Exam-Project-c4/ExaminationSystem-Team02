namespace exam_system.Features.Quizzes.AdminGetQuizDetail.ViewModels;

public sealed record QuizSettingsViewModel(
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
