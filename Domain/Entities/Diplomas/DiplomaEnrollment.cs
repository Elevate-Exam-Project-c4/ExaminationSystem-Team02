using exam_system.Domain.Common;
using exam_system.Domain.Entities.Identity;
namespace exam_system.Domain.Entities.Diplomas
{
    public class DiplomaEnrollment : BaseEntity
    {
        public Guid StudentId { get; set; } = default!;
        public ApplicationUser Student { get; set; } = default!;
        public Guid DiplomaId { get; set; }

        public Diploma Diploma { get; set; } = default!;

        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    }
}
