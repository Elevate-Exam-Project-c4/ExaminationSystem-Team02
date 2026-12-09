using exam_system.Common.Enums.Attempt;
using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Shared.Pagination;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Queries;

public record StudentBrowseDiplomasQuery(Guid StudentId, int PageIndex, int PageSize)
    : IRequest<RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>>;

public class StudentBrowseDiplomasQueryHandler(IGenericRepository<Diploma> diplomaRepo)
    : IRequestHandler<StudentBrowseDiplomasQuery, RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>>
{
    public async Task<RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>> Handle(
        StudentBrowseDiplomasQuery query, CancellationToken cancellationToken)
    {
        var validDiplomas = diplomaRepo.GetAll().AsNoTracking()
            .Where(d => !d.IsDeleted && d.Quizzes.Any(q => q.Status == QuizStatus.Published && !q.IsDeleted));

        var items = await validDiplomas.OrderBy(d => d.Id)
            .Skip(checked((int)(((long)query.PageIndex - 1) * query.PageSize)))
            .Take(query.PageSize)
            .Select(d => new StudentBrowseDiplomasDto
            {
                DiplomaId = d.Id,
                DiplomaTitle = d.Title,
                DiplomaDescription = d.Description,
                IsEnrolled = d.StudentDiplomaEnrollments.Any(e => e.StudentId == query.StudentId && !e.IsDeleted),
                PublishedQuizesCount = d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted),
                AttemptedQuizzesCount = d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted
                    && q.QuizAttempts.Any(a => a.StudentId == query.StudentId && !a.IsDeleted
                        && (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut))),
                PassedQuizzesCount = d.Quizzes.Count(q => q.Status == QuizStatus.Published && !q.IsDeleted
                    && q.QuizAttempts.Any(a => a.StudentId == query.StudentId && !a.IsDeleted && a.Passed == true
                        && (a.Status == AttemptStatus.Submitted || a.Status == AttemptStatus.TimedOut)))
            }).ToListAsync(cancellationToken);

        return RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>.Ok(new()
        {
            Items = items, PageIndex = query.PageIndex, PageSize = query.PageSize,
            TotalCount = await validDiplomas.CountAsync(cancellationToken)
        });
    }
}