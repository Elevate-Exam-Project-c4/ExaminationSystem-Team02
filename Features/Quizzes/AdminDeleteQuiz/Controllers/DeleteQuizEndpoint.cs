
using exam_system.Features.Quizzes.AdminDeleteQuiz.Orchestrators;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Controllers
{
    [Route("api/admin/quizzes")]
    [Authorize(Roles = "Admin")]
    public class DeleteQuizEndpoint : ParentController
    {
        private readonly IMediator _mediator;

        public DeleteQuizEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpDelete("{quizId:guid}")]
        public async Task<EndpointResponse> Delete(
            [FromRoute] Guid quizId,
            CancellationToken cancellationToken)
        {
            var orchestrator = new DeleteQuizOrchestrator(quizId);

            var result = await _mediator.Send(
                orchestrator,
                cancellationToken);

            var response = ResultMapper.Map(
                result,
                successMessage: "Quiz deleted successfully.",
                successStatusCode: StatusCodes.Status200OK);

            Response.StatusCode = response.StatusCode;

            return response;
        }
    }
}
