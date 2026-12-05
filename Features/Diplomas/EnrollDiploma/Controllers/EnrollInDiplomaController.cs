using Azure;
using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace exam_system.Features.Diplomas.EnrollDiploma.Controllers
{
    public class EnrollInDiplomaController : ParentController
    {
        private readonly IMediator _mediator;

        public EnrollInDiplomaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("{DiplomaId}")]
        public async Task<ActionResult<EndpointResponse>> EnrollDiploma(Guid DiplomaId,CancellationToken cancellationToken)
        {
            var studentId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var command = await _mediator.Send(new EnrollInDiplomaCommand(studentId, DiplomaId), cancellationToken);

            var result = ResultMapper.Map(command,"Enrolled Successfully",201);

            return StatusCode(result.StatusCode, result);

        }
    }
}
