using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Quizzes.AdminCreateQuiz.Dtos;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.AdminGetQuizDetail.ViewModels;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Dtos;
using exam_system.Features.Shared.BaseController;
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
        [FromBody] QuizSettingsRequestDto request,
        CancellationToken cancellationToken = default)
        {
            var command = new CreateQuizCommand(diplomaId, request);
            var result = await Mediator.Send(command, cancellationToken);
            return ProcessResponse(result);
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

            if (!result.Success)
                return ProcessResponse(result);

            var dto = result.Data!;
            var viewModel = new QuizSettingsViewModel(
                dto.Id,
                dto.DiplomaId,
                dto.Title,
                dto.Instructions,
                dto.StartDate,
                dto.EndDate,
                dto.DurationMinutes,
                dto.PassScore,
                dto.MaxAttempts,
                dto.Status);

            return Ok(viewModel);
        }

        [HttpPut("{quizId:guid}")]
        public async Task<ActionResult> Update(
            Guid diplomaId,
            Guid quizId,
            [FromBody] UpdatedQuizSettingsRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var command = new UpdateQuizCommand(diplomaId, quizId, request);
            var result = await Mediator.Send(command, cancellationToken);
            return ProcessResponse(result);
        }
    }
}
