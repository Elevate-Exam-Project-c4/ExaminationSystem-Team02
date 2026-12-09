namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs
{
    public sealed record ActiveQuestionsValidationDto(
        IReadOnlyList<Guid> InvalidQuestionIds
    );
}
