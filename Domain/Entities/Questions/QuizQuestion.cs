using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Questions
{
    public class QuizQuestion 
    {
        public Guid QuizId { get; set; }

        public Guid QuestionId { get; set; }

        public int OrderIndex { get; set; }

        public Quiz Quiz { get; set; } = null!;

        public Question Question { get; set; } = null!;
    }
}
