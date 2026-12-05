using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using exam_system.Features.Diplomas.AdminUpdateDiploma.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Controllers
{
    [Route("api/admin/[controller]")]
    //[Authorize(Roles="Admin")]
    public class UpdateDiplomaController : ParentController
    {
        private readonly IMediator Mediator;

        public UpdateDiplomaController(IMediator mediator)
        {
            Mediator = mediator;
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<EndpointResponse>> UpdateDiploma([FromRoute] Guid id, [FromBody] UpdateDiplomaVM model, CancellationToken cancellationToken)
        {
            var command = new UpdateDiplomaCommand(id,model.Title,model.Description);

            var result = await Mediator.Send(command, cancellationToken);

            var response = ResultMapper.Map(result,"Diploma Updated Successfully",200);

            return StatusCode(response.StatusCode, response);
        }
    }

}