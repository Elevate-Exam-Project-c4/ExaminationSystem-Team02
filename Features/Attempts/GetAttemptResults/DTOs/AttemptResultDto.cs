namespace exam_system.Features.Attempts.GetAttemptResults.DTOs
{
    public class AttemptResultDto
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; }
        public decimal? Score { get; set; }
        public bool? Passed { get; set; }
        public decimal? BestScore { get; set; }
        public DateTime? SubmissionTime { get; set; }
        public ICollection<DetailedَQuestionReviewDto> DetailedReview { get; set; } = new List<DetailedَQuestionReviewDto>();
    }
}
