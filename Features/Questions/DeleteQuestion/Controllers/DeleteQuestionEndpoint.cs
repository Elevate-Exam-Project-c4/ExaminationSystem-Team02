using exam_system.Features.Questions.DeleteQuestion.Orchestrators;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Questions.DeleteQuestion.Controllers
{
    [Route("api/admin/questions")]
    // [Authorize(Roles = "Admin")]
    public class DeleteQuestionEndpoint : ParentController
    {
        private readonly IMediator _mediator;
        public DeleteQuestionEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpDelete("{id}")]
        public async Task<EndpointResponse> Delete([FromRoute] Guid id,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteQuestionOrchestrator(id),cancellationToken);

            var response = ResultMapper.Map(
                result,
                successMessage:"Question deleted successfully.");

            Response.StatusCode = response.StatusCode;
            return response;
        }
    }
}
