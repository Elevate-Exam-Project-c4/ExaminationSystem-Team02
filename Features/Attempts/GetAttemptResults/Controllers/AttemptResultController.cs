using exam_system.Features.Attempts.GetAttemptResults.Queries;
using exam_system.Features.Attempts.GetAttemptResults.ViewModels;
using exam_system.Features.Diplomas.GetStudentDashboard.Queries;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace exam_system.Features.Attempts.GetAttemptResults.Controllers
{
    public class AttemptResultController : ParentController
    {
        private readonly IMediator _mediator;

        public AttemptResultController(IMediator mediator) : base(mediator)
        {
        }

        [Authorize(Roles = "Student")]
        [HttpGet("{attemptId:guid}/results")]
        public async Task<ActionResult<EndpointResponse<AttemptResultVM>>> GetAttemptResult (Guid attemptId,  CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(User.FindFirstValue("sub"), out var studentId) || studentId == Guid.Empty)
                return Unauthorized();

            var result = await _mediator.Send(new GetAttemptResultsQuery(studentId,attemptId), cancellationToken);

            var response = ResultMapper.Map(
                result,
                data => new AttemptResultVM
                {
                    AttemptId = data.AttemptId,
                    QuizId = data.QuizId,
                    QuizTitle = data.QuizTitle,
                    Score = data.Score,
                    Passed = data.Passed,
                    BestScore = data.BestScore,
                    SubmissionTime = data.SubmissionTime,

                    DetailedReview = data.DetailedReview
                        .Select(question => new DetailedQuestionReviewVM
                        {
                            Question = question.Question,

                            Choices = question.Choices
                                .Select(choice => new ChoiceVM
                                {
                                    Text = choice.Text,
                                    IsCorrect = choice.IsCorrect
                                })
                                .ToList(),

                            YourChoice = question.YourChoice,
                            CorrectChoice = question.CorrectChoice,
                            Explanation = question.Explanation
                        })
                        .ToList()
                },
                "Attempt results retrieved successfully",
                StatusCodes.Status200OK
            );

            return StatusCode(response.StatusCode, response);
        }
    }
}
