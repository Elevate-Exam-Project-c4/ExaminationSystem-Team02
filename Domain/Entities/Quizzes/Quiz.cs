using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Domain.Entities.Questions;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Quizzes
{
    public class Quiz : BaseEntity, ISoftDeletable
    {
        public string Title { get; set; } = default!;

        public string? Instructions { get; set; }

        public DateTimeOffset StartDate { get; set; }

        public DateTimeOffset EndDate { get; set; }

        public int DurationMinutes { get; set; }

        public decimal PassScore { get; set; } = 60.00m;

        public int? MaxAttempts { get; set; }

        public QuizStatus Status { get; set; }
            = QuizStatus.Draft;

        public DateTime? PublishedAt { get; set; }

        public Guid DiplomaId { get; set; }

        public Diploma Diploma { get; set; } = default!;

        public ICollection<QuizAttempt> QuizAttempts
        { get; set; } = new HashSet<QuizAttempt>();
        public ICollection<QuizQuestion> QuizQuestions { get; set; }
    = new HashSet<QuizQuestion>();
    }
}
