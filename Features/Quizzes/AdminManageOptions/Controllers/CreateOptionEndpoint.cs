using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Quizzes.AdminManageOptions.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminManageOptions.Controllers
{
    [Route("api/options")]
    // [Authorize(Roles = "Admin")]
    public class CreateOptionEndpoint : ParentController
    {
        private readonly IMediator _mediator;

        public CreateOptionEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<EndpointResponse<Guid>> Create(
            [FromBody] CreateOptionViewModel model,
            CancellationToken cancellationToken)
        {
            var command = new CreateOptionCommand(model.Text);

            var result = await _mediator.Send(
                command, cancellationToken);

            var response = ResultMapper.Map<Guid, Guid>(
                result,
                id => id,
                successMessage: "Option created successfully.",
                successStatusCode: StatusCodes.Status201Created);

            Response.StatusCode = response.StatusCode;

            return response;
        }
    }
}