using exam_system.Common.Enums.Attempt;
using exam_system.Common.Enums.Quiz;
using exam_system.Common.Enums.User;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Shared.Pagination;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Queries
{
    public record StudentBrowseDiplomasQuery(Guid StudentId,int PageIndex,int PageSize) : IRequest<RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>>;

    public class StudentBrowseDiplomasQueryHandler : IRequestHandler<StudentBrowseDiplomasQuery, RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepo;
        private readonly UserManager<ApplicationUser> _usersRepo;
        private readonly IGenericRepository<DiplomaEnrollment> _enrollmentsRepo;
        private readonly IGenericRepository<QuizAttempt> _quizAttemptsRepo;

        public StudentBrowseDiplomasQueryHandler(IGenericRepository<Diploma> diplomaRepo, UserManager<ApplicationUser> usersRepo, IGenericRepository<DiplomaEnrollment> enrollmentsRepo, IGenericRepository<QuizAttempt> quizAttemptsRepo)
        {
            _diplomaRepo = diplomaRepo;
            _usersRepo = usersRepo;
            _enrollmentsRepo = enrollmentsRepo;
            _quizAttemptsRepo = quizAttemptsRepo;
        }

        public async Task<RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>> Handle(StudentBrowseDiplomasQuery query, CancellationToken cancellationToken)
        {
            var student = await _usersRepo.FindByIdAsync(query.StudentId.ToString());

            if (student == null||student.UserType==UserTypes.Student)
            { 
                return RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>.Fail(Error
                    .NotFound(
                    "StudentId.NotFound", "Student Id is not found..."
                    ));
            }


            var enrollments = _enrollmentsRepo.GetAllAsync().Where(e => e.StudentId == query.StudentId&&!e.IsDeleted);

            var studentAttemptes = _quizAttemptsRepo.GetAllAsync().Where(qa => qa.StudentId == query.StudentId
            &&!qa.IsDeleted
            &&!qa.Quiz.IsDeleted
            &&(qa.Status==AttemptStatus.Submitted|| qa.Status == AttemptStatus.TimedOut));

            var validDiplomas = _diplomaRepo.GetAllAsync()
                .Where(d => !d.IsDeleted &&
                     d.Quizzes.Any(q =>
                     q.Status == QuizStatus.Published &&
                    !q.IsDeleted));
            
            var diplomas = await validDiplomas
                .OrderBy(d=>d.Id)
                .Skip((query.PageIndex-1)*query.PageSize)
                .Take(query.PageSize)
                .Select(d=>new StudentBrowseDiplomasDto
            {
                DiplomaId = d.Id,
                DiplomaTitle = d.Title,
                DiplomaDescription = d.Description,
                IsEnrolled = enrollments.Any(e=>e.DiplomaId==d.Id),
                AttemptedQuizzesCount =d.Quizzes.Count(q=>q.Status == QuizStatus.Published&&studentAttemptes.Any(qa=>qa.QuizId==q.Id)),
                PassedQuizzesCount = d.Quizzes.Count(q => q.Status == QuizStatus.Published && studentAttemptes.Any(qa => qa.QuizId == q.Id&&qa.Passed==true)),
            }).ToListAsync(cancellationToken);


            var paginatedResult = new PaginatedResult<StudentBrowseDiplomasDto>
            {
                Items = diplomas,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize,
                TotalCount = await validDiplomas.CountAsync(cancellationToken)
            };

            return RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>.Ok(paginatedResult);
        }
    }
}
