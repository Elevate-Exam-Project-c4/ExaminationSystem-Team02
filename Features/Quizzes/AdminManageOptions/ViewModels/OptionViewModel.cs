namespace exam_system.Features.Quizzes.AdminManageOptions.ViewModels
{
    public class OptionViewModel
    {
        public Guid Id { get; set; }

        public string Text { get; set; } = default!;

        public bool IsInUse { get; set; }
    }
}
