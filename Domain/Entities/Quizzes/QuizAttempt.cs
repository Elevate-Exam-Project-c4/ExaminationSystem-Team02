using exam_system.Common.Enums.Attempt;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Quizzes
{
    public class QuizAttempt : BaseEntity, ISoftDeletable
    {
        public Guid QuizId { get; set; }

        public Guid StudentId { get; set; }

        public AttemptStatus Status { get; set; }
            = AttemptStatus.InProgress;

        public DateTime StartTime { get; set; }

        public DateTime Deadline { get; set; }

        public int NavigationVersion { get; set; } = 0;

        public int CurrentQuestionIndex { get; set; } = 0;

        public DateTime? SubmittedAt { get; set; }

        public decimal? Score { get; set; }

        public bool? Passed { get; set; }

        public string QuizTitleSnapshot { get; set; }
            = default!;

        public decimal PassScoreSnapshot { get; set; }
        public Quiz Quiz { get; set; } = default!;

        public ApplicationUser Student { get; set; }
            = default!;

        public ICollection<AttemptAnswer> AttemptAnswers
        { get; set; } = new HashSet<AttemptAnswer>();
        public ICollection<AttemptQuestion> AttemptQuestions
        { get; set; } = new HashSet<AttemptQuestion>();

    }
}
