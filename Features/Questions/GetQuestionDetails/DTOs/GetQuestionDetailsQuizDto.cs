namespace exam_system.Features.Questions.GetQuestionDetails.DTOs
{
    public record GetQuestionDetailsQuizDto(
     Guid Id,
     string Title,
     string Status,
     bool HasAttempts);
}
