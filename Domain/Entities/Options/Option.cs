using exam_system.Domain.Common;
using exam_system.Domain.Entities.Questions;

namespace exam_system.Domain.Entities.Options
{
    public class Option : BaseEntity, ISoftDeletable
    {
        public string Text { get; set; } = default!;

        public ICollection<QuestionOption> QuestionOptions { get; set; } = new List<QuestionOption>();
    }
}
