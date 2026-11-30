using exam_system.Domain.Common;
namespace exam_system.Domain.Entities.Attempts
{
    public class AnswerOption : BaseEntity<Guid>
    {

        public string Text { get; set; } = default!;
        
    }
}
