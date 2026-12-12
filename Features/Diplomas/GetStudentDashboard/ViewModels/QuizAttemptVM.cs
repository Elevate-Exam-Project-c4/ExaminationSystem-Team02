using exam_system.Common.Enums.Attempt;

namespace exam_system.Features.Diplomas.GetStudentDashboard.ViewModels
{
    public class QuizAttemptVM
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; }
        public decimal? Score { get; set; }
        public AttemptStatus Status { get; set; }
        public bool? Passed { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? SubmittedAt { get; set; }
    }
}
