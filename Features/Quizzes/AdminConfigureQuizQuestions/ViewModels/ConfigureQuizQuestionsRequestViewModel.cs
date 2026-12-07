namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.ViewModels
{
    public class ConfigureQuizQuestionsRequestViewModel
    {
        public List<QuizQuestionItemViewModel>? Questions { get; set; }
    }

    public class QuizQuestionItemViewModel
    {
        public Guid QuestionId { get; set; }

        public int OrderIndex { get; set; }
    }
}
