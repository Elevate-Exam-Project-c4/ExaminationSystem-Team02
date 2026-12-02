using exam_system.Features.Questions.BrowseQuestions.DTOs;
using exam_system.Features.Shared.Pagination;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Questions.BrowseQuestions.Queries
{
    public record BrowseQuestionsQuery(string? Search,int PageIndex = 1,int PageSize = 10) : IRequest<RequestResponse<PaginatedResult<BrowseQuestionsDto>>>;

}
