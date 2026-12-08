using exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminCreateQuiz.ViewModels;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.AdminGetQuizDetail.ViewModels;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminUpdateQuiz.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Controllers
{
    [Route("api/admin/diplomas/{diplomaId:guid}/quizzes")]
    public class AdminQuizSettingsController : ParentController
    {
        public AdminQuizSettingsController(IMediator mediator) : base(mediator)
        {
        }

        [HttpPost]
        public async Task<ActionResult> Create(
        Guid diplomaId,
        [FromBody] QuizSettingsRequestViewModel request,
        CancellationToken cancellationToken = default)
        {
            var orchestrator = new CreateQuizOrchestrator(
                diplomaId,
                request.Title,
                request.Instructions,
                request.StartDate,
                request.EndDate,
                request.DurationMinutes,
                request.PassScore,
                request.MaxAttempts);
            var result = await Mediator.Send(orchestrator, cancellationToken);
            return ProcessResponse(result, StatusCodes.Status201Created);
        }

        [HttpGet("{quizId:guid}")]
        public async Task<ActionResult<QuizSettingsViewModel>> Get(
                                                               Guid diplomaId,
                                                               Guid quizId,
                                                               CancellationToken cancellationToken = default)
        {
            var result = await Mediator.Send(
                new GetQuizSettingsQuery(diplomaId, quizId),
                cancellationToken);

            var response = ResultMapper.Map(
                result,
                dto => new QuizSettingsViewModel(
                    dto!.Id,
                    dto.DiplomaId,
                    dto.Title,
                    dto.Instructions,
                    dto.StartDate,
                    dto.EndDate,
                    dto.DurationMinutes,
                    dto.PassScore,
                    dto.MaxAttempts,
                    dto.Status));

            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{quizId:guid}")]
        public async Task<ActionResult> Update(
            Guid diplomaId,
            Guid quizId,
            [FromBody] UpdatedQuizSettingsRequestViewModel request,
            CancellationToken cancellationToken = default)
        {
            var orchestrator = new UpdateQuizOrchestrator(
                diplomaId,
                quizId,
                request.Title,
                request.Instructions,
                request.StartDate,
                request.EndDate,
                request.DurationMinutes,
                request.PassScore,
                request.MaxAttempts);
            var result = await Mediator.Send(orchestrator, cancellationToken);
            return ProcessResponse(result);
        }
    }
}
