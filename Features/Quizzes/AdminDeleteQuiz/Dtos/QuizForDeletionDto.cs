using exam_system.Common.Enums.Quiz;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Dtos
{
    public class QuizForDeletionDto
    {
        public Guid QuizId { get; set; }
        public Guid DiplomaId { get; set; }
        public QuizStatus Status { get; set; }
    }
}
