using exam_system.Domain.Common;
using exam_system.Domain.Entities.Options;

namespace exam_system.Domain.Entities.Attempts
{
    public class AttemptQuestionOption: BaseEntity, IImmutableSnapshotEntity
    {
        public Guid AttemptId { get; set; }

        public Guid QuestionId { get; set; }

        public Guid OptionId { get; set; }

        public string Text { get; set; } = default!;

        public bool IsCorrect { get; set; }

        public int OrderIndex { get; set; }
        public AttemptQuestion AttemptQuestion { get; set; }
            = default!;

        public Option Option { get; set; } = default!;
    }
}
