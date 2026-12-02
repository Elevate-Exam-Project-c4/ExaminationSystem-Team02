namespace exam_system.Features.Questions.GetQuestionDetails.DTOs
{
    public record GetQuestionDetailsOptionDto(
    Guid Id,
    string Text,
    bool IsCorrect,
    int OrderIndex);
}
