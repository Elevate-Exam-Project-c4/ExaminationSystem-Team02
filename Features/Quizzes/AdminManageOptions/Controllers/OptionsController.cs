using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using exam_system.Features.Quizzes.AdminManageOptions.ViewModels;
using exam_system.Features.Shared.EndpointResponse;
using exam_system.Features.Shared.Pagination;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Results = global::exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminManageOptions.Controllers
{
    [Route("api/options")]
    [ApiController]
    //[Authorize(Roles = "Admin")]
    public class OptionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OptionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOption(
            [FromBody] CreateOptionViewModel model,
            CancellationToken cancellationToken)
        {
            var command = new CreateOptionCommand(model.Text);

            Results.RequestResponse<OptionDto> result =
                await _mediator.Send(command, cancellationToken);

            var response = ResultMapper.Map<OptionDto, OptionViewModel>(
                result,
                dto => new OptionViewModel
                {
                    Id = dto.Id,
                    Text = dto.Text,
                    IsInUse = dto.IsInUse
                },
                successMessage: "Option created successfully.",
                successStatusCode: StatusCodes.Status201Created
            );

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetOptionById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var query = new GetOptionByIdQuery(id);

            Results.RequestResponse<OptionDto> result =
                await _mediator.Send(query, cancellationToken);

            var response = ResultMapper.Map<OptionDto, OptionViewModel>(
                result,
                dto => new OptionViewModel
                {
                    Id = dto.Id,
                    Text = dto.Text,
                    IsInUse = dto.IsInUse
                },
                successMessage: "Option retrieved successfully.",
                successStatusCode: StatusCodes.Status200OK
            );

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet]
        public async Task<IActionResult> BrowseOptions(
        [FromQuery] BrowseOptionsViewModel model,
        CancellationToken cancellationToken)
        {
            var query = new BrowseOptionsQuery(
                model.Search,
                model.PageIndex,
                model.PageSize);

            var result = await _mediator.Send(
                query,
                cancellationToken);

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
                successStatusCode: StatusCodes.Status200OK
            );

            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateOption(
            [FromRoute] Guid id,
            [FromBody] UpdateOptionViewModel model,
            CancellationToken cancellationToken)
        {
            var command = new UpdateOptionCommand(
                id,
                model.Text);

            var result = await _mediator.Send(
                command,
                cancellationToken);

            var response = ResultMapper.Map<OptionDto, OptionViewModel>(
                result,
                dto => new OptionViewModel
                {
                    Id = dto.Id,
                    Text = dto.Text,
                    IsInUse = dto.IsInUse
                },
                successMessage: "Option updated successfully.",
                successStatusCode: StatusCodes.Status200OK);

            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteOption(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
                {
            var command = new DeleteOptionCommand(id);

            var result = await _mediator.Send(
                command,
                cancellationToken);

            var response = ResultMapper.Map(
                result,
                successMessage: "Option deleted successfully.",
                successStatusCode: StatusCodes.Status200OK);

            return StatusCode(response.StatusCode, response);
        }
    }


}
