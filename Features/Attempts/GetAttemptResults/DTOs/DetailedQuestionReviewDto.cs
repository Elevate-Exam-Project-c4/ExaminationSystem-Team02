using exam_system.Domain.Entities.Questions;

namespace exam_system.Features.Attempts.GetAttemptResults.DTOs
{
    public class DetailedَQuestionReviewDto
    {
        public string Question { get; set; } = default!;

        public ICollection<ChoiceDto> Choices { get; set; }
            = new List<ChoiceDto>();

        public string? YourChoice { get; set; }
        public bool? IsCorrect { get; set; }
        public string? CorrectChoice { get; set; }

        public string? Explanation { get; set; }
    }

}
