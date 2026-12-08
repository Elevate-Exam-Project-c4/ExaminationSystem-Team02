using exam_system.Features.Identity.Login.Orchestrators;
using exam_system.Features.Identity.Login.ViewModels;
using exam_system.Features.Identity.RateLimit;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace exam_system.Features.Identity.Login.Controllers;

public sealed class LoginController (IMediator mediator) : ParentController(mediator)
{
    private readonly IMediator _mediator = mediator;

    [EnableRateLimiting(RateLimitPolicyNames.Auth)]
    [HttpPost]
    public async Task<ActionResult> Login(LoginRequestViewModel request, CancellationToken ct)
    {
        var result = await _mediator.Send(new LoginOrchestrator(request.Email, request.Password), ct);

        var response = ResultMapper.Map(result, dto => new LoginResponseViewModel(
            dto.Id,
            dto.Email,
            dto.FullName,
            dto.Role.ToString(),
            dto.AccessToken,
            dto.AccessTokenExpiresAt),
            successMessage: "LoggedIn Successfully");
        // Append the refresh token in the cookie
        if (result.Success)
        {
            string refreshToken = result.Data.RefreshToken;
            DateTimeOffset refreshTokenExpirationDate = result.Data.RefreshTokenExpiresAt;
            Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions()
            {
                Expires = refreshTokenExpirationDate,
                Path = "/api/refresh"
            });
        }

        return StatusCode(response.StatusCode, response);

    }
}
