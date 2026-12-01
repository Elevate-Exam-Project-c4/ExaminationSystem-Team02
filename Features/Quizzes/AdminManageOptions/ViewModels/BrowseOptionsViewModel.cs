namespace exam_system.Features.Quizzes.AdminManageOptions.ViewModels
{
    public class BrowseOptionsViewModel
    {
        public string? Search { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}
