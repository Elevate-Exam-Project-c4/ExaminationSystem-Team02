namespace exam_system.Features.Questions.GetQuestionModificationState.DTOs
{
    public record GetQuestionModificationStateDto(bool HasPublishedQuizzes,bool HasAttemptedQuizzes)
    {
        public bool IsLocked => HasPublishedQuizzes || HasAttemptedQuizzes;
    }
}
