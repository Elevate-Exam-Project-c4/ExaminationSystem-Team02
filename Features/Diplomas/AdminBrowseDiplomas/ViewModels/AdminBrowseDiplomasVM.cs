namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.ViewModels
{
    public class AdminBrowseDiplomasVM
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = default!;

        public string? Description { get; set; }

        public int TotalQuizzes { get; set; }

        public int PublishedQuizzes { get; set; }

        public int ActiveEnrollments { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
