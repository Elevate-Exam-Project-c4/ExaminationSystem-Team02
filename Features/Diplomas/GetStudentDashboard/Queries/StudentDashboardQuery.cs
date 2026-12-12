using exam_system.Common.Enums.Attempt;
using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.GetStudentDashboard.DTOs;
using exam_system.Features.Shared.Pagination;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Org.BouncyCastle.Asn1.Cms;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Queries
{
    public record StudentDashboardQuery(Guid StudentId) : IRequest<RequestResponse<IEnumerable<StudentDashboardDto>>>;


    public class StudentDashboardQueryHandler : IRequestHandler<StudentDashboardQuery, RequestResponse<IEnumerable<StudentDashboardDto>>>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepo;
        private readonly IGenericRepository<QuizAttempt> _quizAttemptsRepo;

        public StudentDashboardQueryHandler(IGenericRepository<Diploma> diplomaRepo, IGenericRepository<QuizAttempt> quizAttemptsRepo)
        {
            _diplomaRepo = diplomaRepo;
            _quizAttemptsRepo = quizAttemptsRepo;
        }

        public async Task<RequestResponse<IEnumerable<StudentDashboardDto>>> Handle(StudentDashboardQuery query, CancellationToken cancellationToken)
        {
            var diplomas = _diplomaRepo.GetAll().Where(d => d.StudentDiplomaEnrollments.Any(e => e.StudentId == query.StudentId&&!e.IsDeleted)&&d.Quizzes.Any(q=>q.Status==QuizStatus.Published&&!q.IsDeleted));
            var allAttempts = _quizAttemptsRepo.GetAll().Where(a => a.StudentId == query.StudentId && !a.IsDeleted && (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut));
            var OrderdAttemptes = _quizAttemptsRepo.GetAll().Where(a => a.StudentId == query.StudentId && !a.IsDeleted).OrderByDescending(qa => qa.SubmittedAt ?? qa.StartTime);
            var timequizeattemptes = allAttempts.Select(a => new
            {
                a.QuizId,
                a.StartTime,
                a.SubmittedAt,
                a.Quiz.DiplomaId
            });
            var response = diplomas.Select(d => new StudentDashboardDto
            {
                DiplomaId = d.Id,
                DiplomaTitle = d.Title,
                TimeSpent = timequizeattemptes.Where(qa => qa.DiplomaId == d.Id).Sum(a => (a.SubmittedAt - a.StartTime).Value.TotalMinutes),
                PassedProgress = ((d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted
                    && allAttempts.Any(a => a.Quiz.DiplomaId == d.Id && a.QuizId == q.Id && a.Passed == true)))
                        * 100 /
                        (d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted))
                        ),
                AttemptedProgress = ((d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted
                    && allAttempts.Any(a => a.Quiz.DiplomaId == d.Id && a.QuizId == q.Id)))
                        * 100 /
                        (d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted))
                        ),
                PassRate = allAttempts.Count(a => a.Quiz.DiplomaId == d.Id && !a.Quiz.IsDeleted) == 0
                ? 0 : allAttempts.Count(a => a.Quiz.DiplomaId == d.Id && !a.Quiz.IsDeleted && a.Passed == true)
                        * 100 /
                        allAttempts.Count(a => a.Quiz.DiplomaId == d.Id && !a.Quiz.IsDeleted),
                BestQuizScore = d.Quizzes.Where(q => !q.IsDeleted).Select(q => new QuizScoreDto
                {
                    QuizId = q.Id,
                    QuizTitle = q.Title,
                    BestQuizScore = allAttempts.Where(qa=>qa.QuizId==q.Id)
                                 .Max(a => a.Score)
                }).ToList(),
                AverageAttemptScore = allAttempts.Where(a => a.Quiz.DiplomaId == d.Id).Average(a => a.Score) ?? 0m,
                RecentAttemptes = OrderdAttemptes.Where(a => a.Quiz.DiplomaId == d.Id).Select(qa => new QuizAttemptDto
                {
                    AttemptId = qa.Id,
                    QuizId = qa.QuizId,
                    QuizTitle = qa.Quiz.Title,
                    Score = qa.Score,
                    Status = qa.Status,
                    Passed = qa.Passed,
                    StartTime = qa.StartTime,
                    SubmittedAt = qa.SubmittedAt ?? null
                }).Take(2).ToList()

            }).ToList();
            return RequestResponse<IEnumerable<StudentDashboardDto>>.Ok(response);
        }
    }

}


