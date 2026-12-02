namespace exam_system.Features.Questions.GetQuestionDetails.ViewModels
{
    public record GetQuestionDetailsQuizViewModel(
       Guid Id,
       string Title,
       string Status,
       bool HasAttempts);
}
