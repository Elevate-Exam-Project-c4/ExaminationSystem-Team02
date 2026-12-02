namespace exam_system.Features.Questions.BrowseQuestions.ViewModels
{
    public class BrowseQuestionsRequestViewModel
    {
        public string? Search { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
