namespace exam_system.Features.Diplomas.BrowseDiplomas.ViewModels
{
    public class StudentBrowseDiplomaVM
    {
        public Guid DiplomaId { get; set; }
        public string DiplomaTitle { get; set; } = default!;
        public string? DiplomaDescription { get; set; }
        public bool IsEnrolled { get; set; }
        public int? YourAttemptedQuizzesCount { get; set; }
        public int? YourPassedAttemptedQuizzesCount { get; set; }
    }
}
