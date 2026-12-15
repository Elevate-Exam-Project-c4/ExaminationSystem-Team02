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
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Cms;

namespace exam_system.Features.Diplomas.GetStudentDashboard.Queries
{
    public record StudentDashboardQuery(Guid StudentId) : IRequest<RequestResponse<IEnumerable<StudentDashboardDto>>>;


    public class StudentDashboardQueryHandler : IRequestHandler<StudentDashboardQuery, RequestResponse<IEnumerable<StudentDashboardDto>>>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepo;

        public StudentDashboardQueryHandler(IGenericRepository<Diploma> diplomaRepo)
        {
            _diplomaRepo = diplomaRepo;
        }

        public async Task<RequestResponse<IEnumerable<StudentDashboardDto>>> Handle(StudentDashboardQuery query, CancellationToken cancellationToken)
        {
            var diplomas = _diplomaRepo.GetAll()
                .Where(d => d.StudentDiplomaEnrollments
                .Any(e => e.StudentId == query.StudentId&&!e.IsDeleted));

            var allAttempts = _diplomaRepo.GetAll().SelectMany(d => d.Quizzes).SelectMany(q => q.QuizAttempts).Where(qa => qa.StudentId == query.StudentId && !qa.IsDeleted &&
                (qa.Status == AttemptStatus.Submitted || qa.Status == AttemptStatus.TimedOut));

            var OrderdAttemptes = _diplomaRepo.GetAll().SelectMany(d=>d.Quizzes)
                .SelectMany(q=>q.QuizAttempts)
                .Where(a => a.StudentId == query.StudentId && !a.IsDeleted)
                .OrderByDescending(qa => qa.SubmittedAt ?? qa.StartTime)
                .ThenBy(qa => qa.Id);

            var timequizeattemptes = allAttempts.Select(a => new
            {
                a.QuizId,
                a.StartTime,
                a.SubmittedAt,
                a.Deadline,
                a.Quiz.DiplomaId
            });

            var response = await diplomas.Select( d => new StudentDashboardDto
            {
                DiplomaId = d.Id,
                DiplomaTitle = d.Title,
                TimeSpent = (timequizeattemptes.Where(a => a.SubmittedAt.HasValue&&a.DiplomaId==d.Id).Select(a => (long?)EF.Functions.DateDiffSecond(
                    a.StartTime,
                    a.SubmittedAt!.Value > a.Deadline
                    ? a.Deadline : a.SubmittedAt.Value
                    )).Sum() ?? 0L) /60d,
                
                PassedProgress = (d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted)) == 0 
                ? 0 :
                Math.Round(( d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted
                    && allAttempts.Any(a => a.Quiz.DiplomaId == d.Id && a.QuizId == q.Id && a.Passed == true)))
                        * 100m /
                        (d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted))
                        ,2),

                AttemptedProgress = (d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted)) == 0
                ? 0 :
                Math.Round((d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted
                    && allAttempts.Any(a => a.Quiz.DiplomaId == d.Id && a.QuizId == q.Id)))
                        * 100m /
                        (d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted))
                        ,2),

                PassRate =  allAttempts.Count(a => a.Quiz.DiplomaId == d.Id && !a.Quiz.IsDeleted) == 0
                ? 0 : Math.Round( allAttempts.Count(a => a.Quiz.DiplomaId == d.Id && !a.Quiz.IsDeleted && a.Passed == true)
                        * 100m /
                        allAttempts.Count(a => a.Quiz.DiplomaId == d.Id && !a.Quiz.IsDeleted),2),

                BestQuizScore =  d.Quizzes.Where(q => !q.IsDeleted&&q.Status==QuizStatus.Published)
                .Select(q => new QuizScoreDto
                {
                    QuizId = q.Id,
                    QuizTitle = q.Title,
                    BestQuizScore =  allAttempts.Where(qa=>qa.QuizId==q.Id)
                                 .Max(a => a.Score)
                }).ToList(),

                AverageAttemptScore = allAttempts.Average(a => a.Score) ?? 0m,

                RecentAttemptes = OrderdAttemptes.Where(a => a.Quiz.DiplomaId == d.Id).Select(qa => new QuizAttemptDto
                {
                    AttemptId = qa.Id,
                    QuizId = qa.QuizId,
                    QuizTitle = qa.QuizTitleSnapshot,
                    Score = qa.Score,
                    Status = qa.Status,
                    Passed = qa.Passed,
                    StartTime = qa.StartTime,
                    SubmittedAt = qa.SubmittedAt ?? null
                }).ToList()

            }).ToListAsync(cancellationToken);
            return RequestResponse<IEnumerable<StudentDashboardDto>>.Ok(response);
        }
    }

}


