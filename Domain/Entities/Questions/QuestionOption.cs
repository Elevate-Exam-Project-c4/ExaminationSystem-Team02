using exam_system.Domain.Common;
using exam_system.Domain.Entities.Options;

namespace exam_system.Domain.Entities.Questions
{
    public class QuestionOption : SoftDeletableEntity
    {
        public Guid QuestionId { get; set; }

        public Guid OptionId { get; set; }

        public bool IsCorrect { get; set; }

        public int OrderIndex { get; set; }

        public Question Question { get; set; } = null!;

        public Option Option { get; set; } = null!;
    }
}
