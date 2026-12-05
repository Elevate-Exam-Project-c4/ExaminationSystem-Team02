using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Dtos;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Orchestrators;
using exam_system.Features.Quizzes.AdminConfigureQuestionOptions.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminConfigureQuestionOptions.Controllers
{
    [Route("api/admin/questions")]
    // [Authorize(Roles = "Admin")]
    public class ConfigureQuestionOptionsEndpoint : ParentController
    {
        private readonly IMediator _mediator;

        public ConfigureQuestionOptionsEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpPut("{id}/options")]
        public async Task<EndpointResponse> Configure(
            [FromRoute] Guid id,
            [FromBody] ConfigureQuestionOptionsViewModel model,
            CancellationToken cancellationToken)
        {
            var options = model.Options?.Select(option =>
                option == null ? null! : new QuestionOptionDto
                {
                    OptionId = option.OptionId,
                    IsCorrect = option.IsCorrect,
                    OrderIndex = option.OrderIndex
                }).ToList();

            var result = await _mediator.Send(
                new ConfigureQuestionOptionsOrchestrator(id, options!),
                cancellationToken);

            var response = ResultMapper.Map(
                result,
                successMessage: "Question options configured successfully.");

            Response.StatusCode = response.StatusCode;

            return response;
        }
    }
}