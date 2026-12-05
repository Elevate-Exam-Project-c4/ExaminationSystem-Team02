namespace exam_system.Features.Quizzes.AdminQuizReadiness.Models;

public sealed record QuizReadinessSnapshot(
    Guid QuizId,
    DateTimeOffset? StartDate,
    DateTimeOffset? EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts,
    IReadOnlyList<QuizReadinessQuestionSnapshot> Questions);

public sealed record QuizReadinessQuestionSnapshot(
    Guid QuestionId,
    int OrderIndex,
    bool LinkIsDeleted,
    bool QuestionExists,
    bool QuestionIsDeleted,
    string? QuestionText,
    IReadOnlyList<QuizReadinessChoiceSnapshot> Choices);

public sealed record QuizReadinessChoiceSnapshot(
    Guid ChoiceId,
    bool LinkIsDeleted,
    bool ChoiceExists,
    bool ChoiceIsDeleted,
    bool IsCorrect,
    string? Text);
