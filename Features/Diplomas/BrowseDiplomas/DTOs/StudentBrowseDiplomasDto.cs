using exam_system.Domain.Entities.Identity;

namespace exam_system.Features.Diplomas.BrowseDiplomas.DTOs
{
    public class StudentBrowseDiplomasDto
    {
        public Guid DiplomaId { get; set; }
        public string DiplomaTitle { get; set; } = default!;
        public string? DiplomaDescription { get; set; }
        public bool IsEnrolled { get; set; }
        public int PublishedQuizesCount { get; set; }
        public int? AttemptedQuizzesCount { get; set; }
        public int? PassedQuizzesCount { get; set; }
        public bool Iscompleted => PublishedQuizesCount > 0 && PassedQuizzesCount == PublishedQuizesCount;
    }
}
