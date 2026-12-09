using exam_system.Common.Enums.Quiz;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs
{
    public sealed record QuizConfigurationStateDto(
       Guid QuizId,
       QuizStatus Status,
       bool HasAttempts
   );
}
