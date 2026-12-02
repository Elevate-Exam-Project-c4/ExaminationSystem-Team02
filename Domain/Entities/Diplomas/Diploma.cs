using exam_system.Domain.Common;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Diplomas
{
    public class Diploma : BaseEntity<Guid>
    {
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public ICollection<Quiz> Quizzes { get; set; } = new HashSet<Quiz>();
        public ICollection<DiplomaEnrollment> StudentDiplomaEnrollments { get; set; } = new HashSet<DiplomaEnrollment>();



    }
}
