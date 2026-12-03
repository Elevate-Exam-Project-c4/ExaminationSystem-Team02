using exam_system.Domain.Common;
using exam_system.Domain.Entities.Questions;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Attempts
{
    public class AttemptQuestion: BaseEntity, IImmutableSnapshotEntity
    {
        public Guid AttemptId { get; set; }

        public Guid QuestionId { get; set; }

        public string Text { get; set; } = default!;

        public string? Explanation { get; set; }

        public int OrderIndex { get; set; }
        public QuizAttempt Attempt { get; set; } = default!;

        public Question Question { get; set; } = default!;
        public ICollection<AttemptQuestionOption> AttemptQuestionOptions
        { get; set; } = new HashSet<AttemptQuestionOption>();
        public AttemptAnswer? AttemptAnswer { get; set; }
    }
}
