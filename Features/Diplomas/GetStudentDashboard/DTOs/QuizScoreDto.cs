namespace exam_system.Features.Diplomas.GetStudentDashboard.DTOs
{
    public class QuizScoreDto
    {
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; }
        public decimal? BestQuizScore { get; set; }
    }
}
