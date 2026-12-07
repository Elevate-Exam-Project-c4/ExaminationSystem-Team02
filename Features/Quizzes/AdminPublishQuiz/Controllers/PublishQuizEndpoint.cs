using exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators;
using exam_system.Features.Shared.BaseController;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Controllers;

//[Authorize(Roles = nameof(UserTypes.Admin))]
[Route("api/admin/quizzes")]
public sealed class PublishQuizEndpoint : ParentController
{
    public PublishQuizEndpoint(IMediator mediator)
        : base(mediator)
    {
    }

    [HttpPut("{quizId:guid}/publish")]
    public async Task<ActionResult> Publish(
        Guid quizId,
        CancellationToken cancellationToken = default)
    {
        var reqeust = new PublishQuizOrchestrator(quizId);
        var result = await Mediator.Send(reqeust, cancellationToken);

        if (!result.Success)
        {
            return ProcessResponse(result);
        }

        return ProcessResponse(result);
    }
}
