using exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators;
using exam_system.Features.Shared.BaseController;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Controllers
{
    public class UnPublishQuizEndpoint : ParentController
    {
        public UnPublishQuizEndpoint(IMediator mediator)
        : base(mediator)
        {
        }


        [HttpPut("{quizId:guid}/unpublish")]
        public async Task<ActionResult> Unpublish(
        Guid quizId,
        CancellationToken cancellationToken = default)
        {
            var orchestrator = new UnpublishQuizOrchestrator(quizId);
            var result = await Mediator.Send(orchestrator, cancellationToken);

            return ProcessResponse(result);
        }
    }
}
