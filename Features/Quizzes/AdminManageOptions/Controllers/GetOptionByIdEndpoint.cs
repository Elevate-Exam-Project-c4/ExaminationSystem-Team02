using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Features.Quizzes.AdminManageOptions.Queries;
using exam_system.Features.Quizzes.AdminManageOptions.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminManageOptions.Controllers
{
    [Route("api/options")]
    // [Authorize(Roles = "Admin")]
    public class GetOptionByIdEndpoint : ParentController
    {
        private readonly IMediator _mediator;

        public GetOptionByIdEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}")]
        public async Task<EndpointResponse<OptionViewModel>> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var query = new GetOptionByIdQuery(id);

            var result = await _mediator.Send(
                query, cancellationToken);

            var response = ResultMapper.Map<OptionDto, OptionViewModel>(
                result,
                dto => new OptionViewModel
                {
                    Id = dto.Id,
                    Text = dto.Text,
                    IsInUse = dto.IsInUse
                },
                successMessage: "Option retrieved successfully.",
                successStatusCode: StatusCodes.Status200OK);

            Response.StatusCode = response.StatusCode;

            return response;
        }
    }
}