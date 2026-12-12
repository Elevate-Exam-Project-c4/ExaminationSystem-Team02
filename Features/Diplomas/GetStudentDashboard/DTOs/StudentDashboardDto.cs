using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Features.Diplomas.GetStudentDashboard.DTOs
{
    public class StudentDashboardDto
    {
        public Guid DiplomaId { get; set; }
        public string DiplomaTitle { get; set; } = default!;
        public int AttemptedProgress { get; set; }
        public int PassedProgress { get; set; }

        public ICollection<QuizScoreDto> BestQuizScore { get; set; } = new List<QuizScoreDto>();
        public ICollection<QuizAttemptDto> RecentAttemptes { get; set; } = new List<QuizAttemptDto>();
        public decimal? AverageAttemptScore { get; set; }
        public int PassRate { get; set; }
        public double TimeSpent { get; set; } = default!;
        public bool IsCompleted  => PassedProgress == 100;
    }
}
