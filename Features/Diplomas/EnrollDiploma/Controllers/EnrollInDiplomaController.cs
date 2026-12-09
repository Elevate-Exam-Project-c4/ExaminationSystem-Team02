using Azure;
using exam_system.Features.Diplomas.EnrollDiploma.Orchestrators;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace exam_system.Features.Diplomas.EnrollDiploma.Controllers
{
    [Authorize(Roles = "Student")]
    public class EnrollInDiplomaController : ParentController
    {
        private readonly IMediator _mediator;

        public EnrollInDiplomaController(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("{DiplomaId}")]
        public async Task<ActionResult<EndpointResponse>> EnrollDiploma(Guid DiplomaId,CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(User.FindFirstValue("sub"), out var studentId) || studentId == Guid.Empty)
                return Unauthorized();

            var command = await _mediator.Send(new EnrollInDiplomaOrchestrator(studentId, DiplomaId), cancellationToken);

            var result = ResultMapper.Map(command,"Enrolled Successfully",201);

            return StatusCode(result.StatusCode, result);

        }
    }
}
