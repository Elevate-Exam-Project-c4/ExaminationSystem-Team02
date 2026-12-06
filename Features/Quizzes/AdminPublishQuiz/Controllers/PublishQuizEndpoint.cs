using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.RequestResponseResult;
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
        var command = new PublishQuizCommand(quizId);
        var result = await Mediator.Send(command, cancellationToken);

        if (!result.Success)
        {
            return ProcessResponse((RequestResponse)result);
        }

        return ProcessResponse(result);
    }
}
