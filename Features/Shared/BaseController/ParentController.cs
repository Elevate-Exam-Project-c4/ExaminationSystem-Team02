using exam_system.Features.Shared.EndpointResponse;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Shared.BaseController;

[Route("api/[controller]")]
[ApiController]
public class ParentController : ControllerBase
{
}
namespace exam_system.Features.Shared.BaseController
{
    [ApiController]
    public abstract class ParentController : ControllerBase
    {
        protected readonly IMediator Mediator;

        protected ParentController(IMediator mediator)
        {
            Mediator = mediator;
        }

        protected ActionResult ProcessResponse(
      RequestResponse response,
      int successStatusCode = StatusCodes.Status200OK)
        {
            var endpointResponse = ResultMapper.Map(
                response,
                successStatusCode: successStatusCode);

            return StatusCode(endpointResponse.StatusCode, endpointResponse);
        }

        protected ActionResult ProcessResponse<T>(
            RequestResponse<T> response,
            int successStatusCode = StatusCodes.Status200OK)
        {
            var endpointResponse = ResultMapper.Map(
                response,
                data => data,
                successStatusCode: successStatusCode);

            return StatusCode(endpointResponse.StatusCode, endpointResponse);
        }
    }
}
