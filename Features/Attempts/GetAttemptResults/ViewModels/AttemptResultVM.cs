using exam_system.Features.Attempts.GetAttemptResults.DTOs;

namespace exam_system.Features.Attempts.GetAttemptResults.ViewModels
{
    public class AttemptResultVM
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; }
        public decimal? Score { get; set; }
        public bool? Passed { get; set; }
        public decimal? BestScore { get; set; }
        public DateTime? SubmissionTime { get; set; }
        public ICollection<DetailedQuestionReviewVM> DetailedReview { get; set; } = new List<DetailedQuestionReviewVM>();
    }
}
