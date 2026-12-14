using exam_system.Features.Identity.RateLimit;
using exam_system.Features.Identity.Register.Orchestrators;
using exam_system.Features.Identity.Register.ViewModels;
using exam_system.Features.Identity.VerifyEmailOtp.Orchestrators;
using exam_system.Features.Identity.VerifyEmailOtp.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.VerifyEmailOtp.Controllers;

public class VerifyEmailOtpController (IMediator mediator): ParentController (mediator)
{
    private readonly ISender sender = mediator;

    [EnableRateLimiting(RateLimitPolicyNames.Auth)]
    [HttpPost]
    public async Task<ActionResult> Register(VerifyEmailOtpViewModel request, CancellationToken ct)
    {
        var result = await sender.Send(new VerifyEmailOtpOrchestrator(
            request.Email,
            request.Otp), ct);

        var response = ResultMapper.Map(result);

        return StatusCode(response.StatusCode, response);
    }
}
