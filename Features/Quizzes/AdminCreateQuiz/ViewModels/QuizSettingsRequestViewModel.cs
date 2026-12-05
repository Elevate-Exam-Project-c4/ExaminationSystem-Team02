namespace exam_system.Features.Quizzes.AdminCreateQuiz.ViewModels;

public sealed class QuizSettingsRequestViewModel
{
    public string Title { get; init; } = string.Empty;
    public string? Instructions { get; init; }
    public DateTimeOffset StartDate { get; init; }
    public DateTimeOffset EndDate { get; init; }
    public int DurationMinutes { get; init; }
    public int PassScore { get; init; } = 60;
    public int? MaxAttempts { get; init; }
}
