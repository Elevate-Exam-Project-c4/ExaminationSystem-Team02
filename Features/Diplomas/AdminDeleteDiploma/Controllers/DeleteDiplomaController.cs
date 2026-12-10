using exam_system.Features.Diplomas.AdminDeleteDiploma.Commands;
using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Controllers
{
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class DeleteDiplomaController : ParentController
    {
        private readonly IMediator _mediator;

        public DeleteDiplomaController(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpDelete("{Id}")]
        public async Task<ActionResult<EndpointResponse>> DeleteDiploma([FromRoute] Guid Id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteDiplomaCommand(Id), cancellationToken);

            var response = ResultMapper.Map(result, "Diploma Deleted Successfully", 201);

            return StatusCode(response.StatusCode, response);
        }

    }
}
