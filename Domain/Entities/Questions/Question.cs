using exam_system.Domain.Common;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Questions
{
    public class Question : BaseEntity, ISoftDeletable, IAuditable
    {
        public string QuestionText { get; set; } = null!;
        public string? Explanation { get; set; }
        public ICollection<QuestionOption> QuestionOptions
        { get; set; } = new HashSet<QuestionOption>();

        public ICollection<QuizQuestion> QuizQuestions
        { get; set; } = new HashSet<QuizQuestion>();
    }
}
