namespace exam_system.Features.Questions.GetQuestionDetails.ViewModels
{
    public record GetQuestionDetailsResponseViewModel(
    Guid Id,
    string QuestionText,
    string? Explanation,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int OptionCount,
    int QuizUsageCount,
    bool IsReady,
    bool IsLocked,
    List<GetQuestionDetailsOptionViewModel> Options,
    List<GetQuestionDetailsQuizViewModel> Quizzes);
}
