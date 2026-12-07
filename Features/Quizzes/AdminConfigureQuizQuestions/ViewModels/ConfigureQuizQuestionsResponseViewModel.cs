namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.ViewModels
{
    public sealed record ConfigureQuizQuestionsResponseViewModel(
        Guid QuizId,
        IReadOnlyList<ConfiguredQuizQuestionItemViewModel> Questions
    );

    public sealed record ConfiguredQuizQuestionItemViewModel(
        Guid QuestionId,
        string QuestionText,
        int OrderIndex,
        bool IsReady
    );
}
