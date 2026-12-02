namespace exam_system.Features.Quizzes.AdminCreateQuiz.Dtos
{
    public sealed record QuizSettingsResponseDto(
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
}
