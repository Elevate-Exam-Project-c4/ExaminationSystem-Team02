using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.EnrollDiploma.Orchestrators;
using exam_system.Features.Diplomas.GetStudentDashboard.Queries;
using exam_system.Features.Diplomas.GetStudentDashboard.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentDashboardController : ParentController
    {
        private readonly IMediator _mediator;

        public StudentDashboardController(IMediator mediator) : base(mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<EndpointResponse<IEnumerable<StudentDashboardVM>>>> StudentDashboard (CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(User.FindFirstValue("sub"), out var studentId) || studentId == Guid.Empty)
                return Unauthorized();

            var result = await _mediator.Send( new StudentDashboardQuery(studentId), cancellationToken);

            var response = ResultMapper.Map(
                result,
                data => data.Select(d => new StudentDashboardVM
                {
                    DiplomaId = d.DiplomaId,
                    DiplomaTitle = d.DiplomaTitle,

                    AttemptedProgress = $"{d.AttemptedProgress}%",
                    PassedProgress = $"{d.PassedProgress}%",

                    AverageAttemptScore = d.AverageAttemptScore,
                    PassRate = $"{d.PassRate}%",
                    TimeSpent = d.TimeSpent,

                    BestQuizScore = d.BestQuizScore.Select(q =>
                        new QuizScoreVM
                        {
                            QuizId = q.QuizId,
                            QuizTitle = q.QuizTitle,
                            BestQuizScore = q.BestQuizScore
                        }).ToList(),

                    RecentAttemptes = d.RecentAttemptes.Select(a =>
                        new QuizAttemptVM
                        {
                            AttemptId = a.AttemptId,
                            QuizId = a.QuizId,
                            QuizTitle = a.QuizTitle,
                            Score = a.Score,
                            Status = a.Status,
                            Passed = a.Passed,
                            StartTime = a.StartTime,
                            SubmittedAt = a.SubmittedAt
                        }).ToList()

                }).ToList(),
                "Student Dashboard Retrieved Successfully",
                200);

            return StatusCode(response.StatusCode, response);
        }
    }
}
