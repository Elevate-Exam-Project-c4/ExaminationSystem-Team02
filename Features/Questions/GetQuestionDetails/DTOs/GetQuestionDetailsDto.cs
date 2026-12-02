namespace exam_system.Features.Questions.GetQuestionDetails.DTOs
{
    public record GetQuestionDetailsDto(
    Guid Id,
    string QuestionText,
    string? Explanation,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int OptionCount,
    int QuizUsageCount,
    bool IsReady,
    bool IsLocked,
    List<GetQuestionDetailsOptionDto> Options,
    List<GetQuestionDetailsQuizDto> Quizzes);
}
