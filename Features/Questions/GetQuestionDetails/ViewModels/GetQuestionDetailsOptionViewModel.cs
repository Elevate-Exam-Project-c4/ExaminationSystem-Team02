namespace exam_system.Features.Questions.GetQuestionDetails.ViewModels
{
    public record GetQuestionDetailsOptionViewModel(
        Guid Id,
        string Text,
        bool IsCorrect,
        int OrderIndex
    );
}
