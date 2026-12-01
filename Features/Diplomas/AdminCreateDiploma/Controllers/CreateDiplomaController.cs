using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Controllers
{
    [Route("api/admin/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Admin")]
    public class CreateDiplomaController : ControllerBase
    {
        private readonly IMediator Mediator;

        public CreateDiplomaController(IMediator mediator)
        {
            Mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<EndpointResponse>> CreateDiploma([FromBody] CreateDiplomaCommand command,CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);

            var response = ResultMapper.Map(result, "Diploma Created Successfully", 201);

            return StatusCode(response.StatusCode,response);
        }
    }
}
