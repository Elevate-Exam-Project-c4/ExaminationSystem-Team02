namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.ViewModels
{
    public sealed class QuestionOptionViewModel
    {
        public Guid OptionId { get; set; }

        public bool IsCorrect { get; set; }

        public int OrderIndex { get; set; }
    }
}
