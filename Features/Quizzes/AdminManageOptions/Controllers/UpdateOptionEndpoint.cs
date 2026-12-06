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
    public class UpdateOptionEndpoint : ParentController
    {
        private readonly IMediator _mediator;

        public UpdateOptionEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpPut("{id:guid}")]
        public async Task<EndpointResponse> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateOptionViewModel model,
            CancellationToken cancellationToken)
        {
            var command = new UpdateOptionCommand(
                id,
                model.Text);

            var result = await _mediator.Send(
                command, cancellationToken);

            var response = ResultMapper.Map(
                result,
                successMessage: "Option updated successfully.",
                successStatusCode: StatusCodes.Status200OK);

            Response.StatusCode = response.StatusCode;

            return response;
        }
    }
}