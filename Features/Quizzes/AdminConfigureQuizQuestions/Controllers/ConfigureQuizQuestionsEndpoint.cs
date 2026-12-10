using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.DTOs;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Controllers
{
    [Route("api/admin/quizzes")]
    public sealed class ConfigureQuizQuestionsEndpoint : ParentController
    {
        private readonly IMediator _mediator;

        public ConfigureQuizQuestionsEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }
        // [Authorize(Roles = "Admin")]
        [HttpPut("{quizId:guid}/questions")]
        public async Task<
            EndpointResponse<ConfigureQuizQuestionsResponseViewModel>>
            ConfigureQuizQuestions(
                Guid quizId,
                [FromBody] ConfigureQuizQuestionsRequestViewModel request,
                CancellationToken cancellationToken)
        {
            var questions = request.Questions?
                .Select(q => q is null
                    ? null
                    : new ConfigureQuizQuestionItem(
                        q.QuestionId,
                        q.OrderIndex))
                .ToList();

            var result = await _mediator.Send(
                new ConfigureQuizQuestionsOrchestrator(
                    quizId,
                    questions),
                cancellationToken);

            var response = ResultMapper.Map(
                result,
                MapResponse,
                successMessage:
                    "Quiz questions configured successfully.",
                successStatusCode:
                    StatusCodes.Status200OK);

            Response.StatusCode = response.StatusCode;

            return response;
        }

        private static ConfigureQuizQuestionsResponseViewModel MapResponse(
            ConfiguredQuizQuestionsDto data)
        {
            return new ConfigureQuizQuestionsResponseViewModel(
                data.QuizId,
                data.Questions.Select(q =>
                    new ConfiguredQuizQuestionItemViewModel(
                        q.QuestionId,
                        q.QuestionText,
                        q.OrderIndex,
                        q.IsReady))
                    .ToList()
            );
        }
    }
}
