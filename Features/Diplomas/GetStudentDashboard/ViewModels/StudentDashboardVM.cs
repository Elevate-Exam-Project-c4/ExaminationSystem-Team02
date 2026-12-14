using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;

namespace exam_system.Features.Diplomas.GetStudentDashboard.ViewModels
{
    public class StudentDashboardVM
    {
        public Guid DiplomaId { get; set; }
        public string DiplomaTitle { get; set; } = default!;
        public string AttemptedProgress { get; set; }
        public string PassedProgress { get; set; }

        public ICollection<QuizScoreVM> BestQuizScore { get; set; } = new List<QuizScoreVM>();
        public ICollection<QuizAttemptVM> RecentAttemptes { get; set; } = new List<QuizAttemptVM>();
        public decimal? AverageAttemptScore { get; set; }
        public string PassRate { get; set; }
        public double TimeSpent { get; set; } = default!;
        public bool IsCompleted => int.Parse(PassedProgress) == 100;
    }
}
