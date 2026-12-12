namespace exam_system.Features.Diplomas.GetStudentDashboard.ViewModels
{
    public class QuizScoreVM
    {
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; }
        public decimal? BestQuizScore { get; set; }
    }
}
