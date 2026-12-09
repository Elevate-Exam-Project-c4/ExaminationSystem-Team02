using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using exam_system.Features.Quizzes.AdminManageOptions.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using exam_system.Features.Shared.Pagination;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminManageOptions.Controllers
{
    [Route("api/options")]
    // [Authorize(Roles = "Admin")]
    public class BrowseOptionsEndpoint : ParentController
    {
        private readonly IMediator _mediator;

        public BrowseOptionsEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<EndpointResponse<PaginatedResult<OptionViewModel>>> Browse(
            [FromQuery] BrowseOptionsViewModel model,
            CancellationToken cancellationToken)
        {
            var query = new BrowseOptionsQuery(
                model.Search,
                model.PageIndex,
                model.PageSize);

            var result = await _mediator.Send(
                query, cancellationToken);

            var response = ResultMapper.Map<
                PaginatedResult<OptionDto>,
                PaginatedResult<OptionViewModel>>(
                result,
                data => new PaginatedResult<OptionViewModel>
                {
                    Items = data.Items.Select(dto => new OptionViewModel
                    {
                        Id = dto.Id,
                        Text = dto.Text,
                        IsInUse = dto.IsInUse
                    }).ToList(),

                    PageIndex = data.PageIndex,
                    PageSize = data.PageSize,
                    TotalCount = data.TotalCount
                },
                successMessage: "Options retrieved successfully.",
                successStatusCode: StatusCodes.Status200OK);

            Response.StatusCode = response.StatusCode;

            return response;
        }
    }
}