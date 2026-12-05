namespace exam_system.Features.Quizzes.AdminQuizReadiness.Dtos;

public sealed record ReadinessResultDto(
    Guid QuizId,
    bool IsReady,
    DateTimeOffset CheckedAt,
    IReadOnlyList<ReadinessCheckDto> Checks);
