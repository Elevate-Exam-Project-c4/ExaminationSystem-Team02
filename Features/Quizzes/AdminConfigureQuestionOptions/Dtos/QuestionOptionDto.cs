namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Dtos
{
    public sealed class QuestionOptionDto
    {
        public Guid OptionId { get; set; }
        public bool IsCorrect { get; set; }
        public int OrderIndex { get; set; }
    }
}
