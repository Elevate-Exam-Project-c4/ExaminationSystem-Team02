namespace exam_system.Features.Quizzes.AdminQuizReadiness.Dtos;

public sealed record PublishQuizResultDto(
    Guid QuizId,
    bool Published,
    ReadinessResultDto Readiness);
