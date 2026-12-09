using exam_system.Features.Quizzes.AdminQuizReadiness.Queries;
using exam_system.Features.Shared.BaseController;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminQuizReadiness.Controllers;

//[Authorize(Roles = nameof(UserTypes.Admin))]
[Route("api/quizzes")]
public sealed class GetQuizReadinessEndpoint : ParentController
{
    public GetQuizReadinessEndpoint(IMediator mediator)
        : base(mediator)
    {
    }

    [HttpGet("{id:guid}/readiness")]
    public async Task<ActionResult> Get(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(
            new GetQuizReadinessQuery(id),
            cancellationToken);
        return ProcessResponse(result);

    }
}
