using exam_system.Features.Quizzes.AdminManageOptions.Commands;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminManageOptions.Controllers
{
    [Route("api/options")]
    // [Authorize(Roles = "Admin")]
    public class DeleteOptionEndpoint : ParentController
    {
        private readonly IMediator _mediator;

        public DeleteOptionEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpDelete("{id:guid}")]
        public async Task<EndpointResponse> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var command = new DeleteOptionCommand(id);

            var result = await _mediator.Send(
                command, cancellationToken);

            var response = ResultMapper.Map(
                result,
                successMessage: "Option deleted successfully.",
                successStatusCode: StatusCodes.Status200OK);

            Response.StatusCode = response.StatusCode;

            return response;
        }
    }
}