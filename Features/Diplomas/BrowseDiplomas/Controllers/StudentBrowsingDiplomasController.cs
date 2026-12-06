using exam_system.Features.Diplomas.AdminBrowseDiplomas.ViewModels;
using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using exam_system.Features.Diplomas.BrowseDiplomas.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using exam_system.Features.Shared.Pagination;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Controllers
{
    public class StudentBrowsingDiplomasController : ParentController
    {
        private readonly IMediator _mediator;

        public StudentBrowsingDiplomasController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [Authorize(Policy = "StudentOnly")]
        [HttpGet]
        public async Task<ActionResult<EndpointResponse<PaginatedResult<StudentBrowseDiplomaVM>>>> GetDiplomasCatalog([FromQuery]int PageIndex, [FromQuery] int PageSize ,CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),
                    out var studentId) || studentId == Guid.Empty)
                        return Unauthorized();

            var result = await _mediator.Send(new StudentBrowseDiplomasQuery(studentId,PageIndex,PageSize), cancellationToken);

            var response = ResultMapper.Map(result, data => new PaginatedResult<StudentBrowseDiplomaVM>
            {
                Items = data.Items.Select(d => new StudentBrowseDiplomaVM
                {
                    DiplomaId = d.DiplomaId,
                    DiplomaTitle = d.DiplomaTitle,
                    DiplomaDescription = d.DiplomaDescription,
                    IsEnrolled = d.IsEnrolled,
                    PublishedQuizesCount = d.PublishedQuizesCount,
                    YourAttemptedQuizzesCount = d.AttemptedQuizzesCount,
                    YourPassedAttemptedQuizzesCount = d.PassedQuizzesCount,
                    IsCompleted = d.Iscompleted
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
