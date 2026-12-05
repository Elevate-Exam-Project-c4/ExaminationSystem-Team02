using exam_system.Features.Diplomas.AdminBrowseDiplomas.ViewModels;
using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using exam_system.Features.Diplomas.BrowseDiplomas.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using exam_system.Features.Shared.Pagination;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Controllers
{
    public class StudentBrowsingDiplomasController : ParentController
    {
        private readonly IMediator _mediator;

        public StudentBrowsingDiplomasController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{StudentId}")]
        public async Task<ActionResult<EndpointResponse<PaginatedResult<StudentBrowseDiplomaVM>>>> GetDiplomasCatalog([FromRoute]Guid StudentId,[FromQuery]int PageIndex, [FromQuery] int PageSize ,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new StudentBrowseDiplomasQuery(StudentId,PageIndex,PageSize), cancellationToken);

            var response = ResultMapper.Map(result, data => new PaginatedResult<StudentBrowseDiplomaVM>
            {
                Items = data.Items.Select(d => new StudentBrowseDiplomaVM
                {
                    DiplomaId = d.DiplomaId,
                    DiplomaTitle = d.DiplomaTitle,
                    DiplomaDescription = d.DiplomaDescription,
                    IsEnrolled = d.IsEnrolled,
                    YourAttemptedQuizzesCount = d.AttemptedQuizzesCount,
                    YourPassedAttemptedQuizzesCount = d.PassedQuizzesCount
                }).ToList(),
                PageIndex = data.PageIndex,
                PageSize = data.PageSize,
                TotalCount = data.TotalCount
            },
            "Diplomas Retrived Successfully",
            200);

            return StatusCode(response.StatusCode, response);
        }
    }
}
