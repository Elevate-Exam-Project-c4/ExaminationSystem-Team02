namespace exam_system.Features.Questions.BrowseQuestions.DTOs
{
    public record BrowseQuestionsDto(
    Guid Id,
    string QuestionText,
    int OptionCount,
    int QuizUsageCount,
    bool IsReady,
    bool IsLocked);
}
