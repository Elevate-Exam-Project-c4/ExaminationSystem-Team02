using exam_system.Features.Questions.GetQuestionDetails.DTOs;
using exam_system.Features.Questions.GetQuestionDetails.Queries;
using exam_system.Features.Questions.GetQuestionDetails.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Questions.GetQuestionDetails.Controllers
{
    [Route("api/admin/questions")]
    // [Authorize(Roles = "Admin")]
    public class GetQuestionDetailsEndpoint : ParentController
    {
        private readonly IMediator _mediator;

        public GetQuestionDetailsEndpoint(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<EndpointResponse<GetQuestionDetailsResponseViewModel>> GetDetails([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var query = new GetQuestionDetailsQuery(id);

            var result = await _mediator.Send(query, cancellationToken);

            var response = ResultMapper.Map<
                GetQuestionDetailsDto,
                GetQuestionDetailsResponseViewModel>(
                    result,
                    data => new GetQuestionDetailsResponseViewModel(
                        data.Id,
                        data.QuestionText,
                        data.Explanation,
                        data.CreatedAt,
                        data.UpdatedAt,
                        data.OptionCount,
                        data.QuizUsageCount,
                        data.IsReady,
                        data.IsLocked,

                        data.Options.Select(o =>
                            new GetQuestionDetailsOptionViewModel(
                                o.Id,
                                o.Text,
                                o.IsCorrect,
                                o.OrderIndex))
                            .ToList(),

                        data.Quizzes.Select(q =>
                            new GetQuestionDetailsQuizViewModel(
                                q.Id,
                                q.Title,
                                q.Status,
                                q.HasAttempts))
                            .ToList()
                    ),
                    successMessage:
                        "Question details retrieved successfully.");

            Response.StatusCode = response.StatusCode;

            return response;
        }
    }
}