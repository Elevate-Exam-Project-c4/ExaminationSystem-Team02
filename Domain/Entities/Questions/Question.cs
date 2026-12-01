using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Questions
{
    public class Question : BaseEntity<Guid>
    {
        public string QuestionText { get; set; } = null!;
        public string? Explanation { get; set; }
    }
}
