using exam_system.Common.Enums.Quiz;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs
{
    public sealed record ConfiguredQuizQuestionsDto(
        Guid QuizId,
        IReadOnlyList<ConfiguredQuizQuestionDto> Questions
    );

    public sealed record ConfiguredQuizQuestionDto(
        Guid QuestionId,
        string QuestionText,
        int OrderIndex,
        bool IsReady
    );
}
