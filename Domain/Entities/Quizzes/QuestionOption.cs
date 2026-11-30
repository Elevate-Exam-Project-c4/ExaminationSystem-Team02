using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Questions;

namespace exam_system.Domain.Entities.Quizzes
{
    public class QuestionOption
    {
        public Guid QuestionId { get; set; }
        public Guid AnswerOptionId { get; set; }

        public bool IsCorrect { get; set; }
        public int OrderIndex { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }

        public Question Question { get; set; } = default!;
        public AnswerOption AnswerOption { get; set; } = default!;


    }
}
