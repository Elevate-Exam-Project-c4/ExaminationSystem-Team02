using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using exam_system.Features.Diplomas.AdminCreateDiploma.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Controllers
{
    [Route("api/admin/[controller]")]
    //[Authorize(Roles = "Admin")]
    public class CreateDiplomaController : ParentController
    {
        private readonly IMediator Mediator;

        public CreateDiplomaController(IMediator mediator)
        {
            Mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<EndpointResponse>> CreateDiploma([FromBody] CreateDiplomaVM model,CancellationToken cancellationToken)
        {
            var command = new CreateDiplomaCommand(model.Title,model.Description);

            var result = await Mediator.Send(command, cancellationToken);

            var response = ResultMapper.Map(result, "Diploma Created Successfully", 201);

            return StatusCode(response.StatusCode,response);
        }
    }
}
