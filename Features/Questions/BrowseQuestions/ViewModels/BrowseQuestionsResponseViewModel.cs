namespace exam_system.Features.Questions.BrowseQuestions.ViewModels
{
    public record BrowseQuestionsResponseViewModel(
    Guid Id,
    string QuestionText,
    int OptionCount,
    int QuizUsageCount,
    bool IsReady,
    bool IsLocked);
}
