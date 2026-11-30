using exam_system.Domain.Common;
namespace exam_system.Domain.Entities.Attempts
{
    public class AnswerOption : BaseEntity<Guid>
    {

        public string Text { get; set; } = default!;

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
