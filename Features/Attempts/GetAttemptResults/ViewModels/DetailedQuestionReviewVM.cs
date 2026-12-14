using exam_system.Features.Attempts.GetAttemptResults.DTOs;

namespace exam_system.Features.Attempts.GetAttemptResults.ViewModels
{
    public class DetailedQuestionReviewVM
    {
        public string Question { get; set; } = default!;

        public ICollection<ChoiceVM> Choices { get; set; }
            = new List<ChoiceVM>();

        public string? YourChoice { get; set; }
        public bool? IsCorrect { get; set; }
        public string? CorrectChoice { get; set; }

        public string? Explanation { get; set; }
    }
}
