using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.EnrollDiploma.Queries;

public record GetEnrollmentEligibilityQuery(Guid StudentId, Guid DiplomaId) : IRequest<RequestResponse<bool>>;

public class GetEnrollmentEligibilityQueryHandler(IGenericRepository<Diploma> diplomaRepo)
    : IRequestHandler<GetEnrollmentEligibilityQuery, RequestResponse<bool>>
{
    public async Task<RequestResponse<bool>> Handle(GetEnrollmentEligibilityQuery query, CancellationToken cancellationToken)
    {
        var eligibility = await diplomaRepo.GetAll().AsNoTracking()
            .Where(d => d.Id == query.DiplomaId && !d.IsDeleted
                && d.Quizzes.Any(q => q.Status == QuizStatus.Published && !q.IsDeleted))
            .Select(d => new
            {
                AlreadyEnrolled = d.StudentDiplomaEnrollments.Any(e => e.StudentId == query.StudentId && !e.IsDeleted)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (eligibility is null)
            return RequestResponse<bool>.Fail(Error.NotFound("Diploma.NotFound", "Diploma was not found"));
        if (eligibility.AlreadyEnrolled)
            return RequestResponse<bool>.Fail(Error.Conflict("Diploma.ExistingStudent", "Student is already enrolled in this diploma"));
        return RequestResponse<bool>.Ok(true);
    }
}