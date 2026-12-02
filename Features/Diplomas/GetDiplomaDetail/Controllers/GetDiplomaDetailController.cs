using System.Security.Claims;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.GetDiplomaDetail.Orchestrators;
using exam_system.Features.Diplomas.GetDiplomaDetail.ViewModels;
using exam_system.Features.Shared.EndpointResponse;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Controllers;

[ApiController]
[Route("api/diplomas")]
// [Authorize(Roles = "Student")] // enable once authentication middleware lands (EXAM-4/8), like the other controllers
public class GetDiplomaDetailController(ISender sender) : ControllerBase
{
    /// <summary>EXAM-117: diploma detail with its published quizzes and per-quiz start/resume eligibility.</summary>
    [HttpGet("{diplomaId:guid}")]
    [ProducesResponseType(typeof(EndpointResponse<DiplomaDetailViewModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(EndpointResponse<DiplomaDetailViewModel>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EndpointResponse<DiplomaDetailViewModel>>> GetDetail(
        [FromRoute] Guid diplomaId,
        CancellationToken cancellationToken)
    {
        RequestResponse<DiplomaDetailDto> result;

        if (Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var studentId))
        {
            result = await sender.Send(
                new GetDiplomaDetailOrchestrator(diplomaId, studentId), cancellationToken);
        }
        else
        {
            result = Error.Unauthorized("Auth.Unauthenticated", "Authentication is required.");
        }

        var response = ResultMapper.Map(
            result,
            DiplomaDetailViewModelMapper.ToViewModel,
            successMessage: "Diploma retrieved successfully.");

        return StatusCode(response.StatusCode, response);
    }
}
