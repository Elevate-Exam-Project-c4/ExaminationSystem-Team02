namespace exam_system.Features.Questions.CreateQuestion.ViewModels
{
    public class CreateQuestionRequestViewModel
    {
        public string QuestionText { get; set; } = string.Empty;
        public string? Explanation { get; set; }
    }
}
