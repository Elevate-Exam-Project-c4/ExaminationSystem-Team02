namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Dtos
{
    public sealed record UnpublishQuizResultDto(
        Guid QuizId,
        bool Published,
        int FinalizedAttempts);
}
