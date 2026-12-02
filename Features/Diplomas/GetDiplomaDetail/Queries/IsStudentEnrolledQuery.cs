using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries;

public sealed record IsStudentEnrolledQuery(Guid DiplomaId, Guid StudentId)
    : IRequest<RequestResponse<bool>>;

public sealed class IsStudentEnrolledQueryHandler(IGenericRepository<DiplomaEnrollment> enrollments)
    : IRequestHandler<IsStudentEnrolledQuery, RequestResponse<bool>>
{
    public async Task<RequestResponse<bool>> Handle(
        IsStudentEnrolledQuery request,
        CancellationToken cancellationToken)
    {
        var enrolled = await enrollments.GetAllAsync()
            .AnyAsync(e => e.DiplomaId == request.DiplomaId && e.StudentId == request.StudentId,
                cancellationToken);

        return RequestResponse<bool>.Ok(enrolled);
    }
}
