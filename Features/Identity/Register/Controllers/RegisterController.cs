using exam_system.Features.Identity.Register.Orchestrators;
using exam_system.Features.Identity.Register.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Identity.Register.Controllers;

public class RegisterController (ISender sender) : ParentController
{
    [HttpPost]
    public async Task<ActionResult> Register(RegisterViewModel request, CancellationToken ct)
    {
        var result = await sender.Send(new RegisterStudentWorkflow(
            request.FullName,
            request.Email,
            request.Password), ct);

        var response = ResultMapper.Map(result,
            successMessage: "Student registered successfully",
            successStatusCode: StatusCodes.Status201Created);

        return StatusCode(response.StatusCode, response);
    }

}
