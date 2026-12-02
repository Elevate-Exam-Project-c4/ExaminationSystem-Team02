namespace exam_system.Features.Quizzes.AdminManageOptions.DTOs
{
    public class OptionDto
    {
        public Guid Id { get; set; }

        public string Text { get; set; } = default!;

        public bool IsInUse { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
