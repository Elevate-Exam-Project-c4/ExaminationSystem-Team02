using exam_system.Features.Questions.BrowseQuestions.DTOs;
using exam_system.Features.Questions.BrowseQuestions.Queries;
using exam_system.Features.Questions.BrowseQuestions.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using exam_system.Features.Shared.Pagination;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Questions.BrowseQuestions.Controllers
{
    [Route("api/admin/questions")]
    // [Authorize(Roles = "Admin")]
    public class BrowseQuestionsEndpoint : ParentController
    {
        private readonly IMediator _mediator;

        public BrowseQuestionsEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<EndpointResponse<PaginatedResult<BrowseQuestionsResponseViewModel>>> Browse([FromQuery] BrowseQuestionsRequestViewModel request,CancellationToken cancellationToken)
        {
            var query = new BrowseQuestionsQuery(request.Search,request.PageIndex,request.PageSize);

            var result = await _mediator.Send(query,cancellationToken);

            var response = ResultMapper.Map<
                PaginatedResult<BrowseQuestionsDto>,
                PaginatedResult<BrowseQuestionsResponseViewModel>>(
                    result,
                    data => new PaginatedResult<
                        BrowseQuestionsResponseViewModel>
                    {
                        Items = data.Items.Select(q =>
                            new BrowseQuestionsResponseViewModel(
                                q.Id,
                                q.QuestionText,
                                q.OptionCount,
                                q.QuizUsageCount,
                                q.IsReady,
                                q.IsLocked))
                            .ToList(),

                        PageIndex = data.PageIndex,
                        PageSize = data.PageSize,
                        TotalCount = data.TotalCount
                    },
                    successMessage:"Questions retrieved successfully.");

            Response.StatusCode = response.StatusCode;

            return response;
        }
    }
}
