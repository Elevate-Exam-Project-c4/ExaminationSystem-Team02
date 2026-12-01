using exam_system.Domain.Common;
using exam_system.Domain.Entities.Questions;
namespace exam_system.Domain.Entities.Attempts
{
    public class AnswerOption : BaseEntity<Guid>
    {

        public string Text { get; set; } = default!;

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        public ICollection<QuestionOption> QuestionOptions { get; set; }
            = new List<QuestionOption>();
    }
}
