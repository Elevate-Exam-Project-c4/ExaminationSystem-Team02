using exam_system.Common.Enums.Quiz;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using exam_system.Features.Shared.Pagination;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Controllers
{
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminGetALLDiplomasController : ParentController
    {
        private readonly IMediator _mediator;

        public AdminGetALLDiplomasController(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<EndpointResponse<PaginatedResult<AdminBrowseDiplomasVM>>>> GetAllDiplomas([FromQuery]AdminBrowseDiplomasRequestVM model ,CancellationToken cancellationToken)
        {
            var query = new AdminBrowseDiplomasQuery(model.PageIndex, model.PageSize);
            var result = await _mediator.Send(query,cancellationToken);

            var response = ResultMapper.Map(result, data => new PaginatedResult<AdminBrowseDiplomasVM>
            {
                Items = data.Items.Select(d => new AdminBrowseDiplomasVM
                {
                    Id = d.Id,
                    Title = d.Title,
                    Description = d.Description,
                    TotalQuizzes = d.TotalQuizzes,
                    PublishedQuizzes = d.PublishedQuizzes,
                    ActiveEnrollments = d.ActiveEnrollments,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt,
                    IsDeleted = d.IsDeleted,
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
