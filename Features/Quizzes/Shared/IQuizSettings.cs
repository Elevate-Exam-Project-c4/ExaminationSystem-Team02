namespace exam_system.Features.Quizzes.Shared;

public interface IQuizSettings
{
    string Title { get; }
    string? Instructions { get; }
    DateTimeOffset StartDate { get; }
    DateTimeOffset EndDate { get; }
    int DurationMinutes { get; }
    decimal PassScore { get; }
    int? MaxAttempts { get; }
}
