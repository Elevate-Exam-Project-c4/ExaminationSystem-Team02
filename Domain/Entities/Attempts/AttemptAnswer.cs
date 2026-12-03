using exam_system.Domain.Common;
using exam_system.Domain.Entities.Options;
using exam_system.Domain.Entities.Questions;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Attempts
{
    public class AttemptAnswer : BaseEntity
    {
        public Guid AttemptId { get; set; }

        public Guid QuestionId { get; set; }

        public Guid? SelectedOptionId { get; set; }

        public bool? IsCorrect { get; set; }

        public DateTime AnsweredAt { get; set; }

        public QuizAttempt Attempt { get; set; } = default!;

        public AttemptQuestion AttemptQuestion { get; set; }
            = default!;

        public AttemptQuestionOption? SelectedOption { get; set; }
        public Question Question { get; set; } = default!;
        public Option? SelectedAnswerOpation { get; set; }
    }
}
