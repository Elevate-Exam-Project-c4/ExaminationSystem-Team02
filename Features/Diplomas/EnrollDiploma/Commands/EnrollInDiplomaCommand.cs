using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas.EnrollDiploma.Commands;

public record EnrollInDiplomaCommand(Guid StudentId, Guid DiplomaId) : ICommand<RequestResponse>;

public class EnrollInDiplomaCommandHandler(IGenericRepository<DiplomaEnrollment> enrollmentRepo)
    : IRequestHandler<EnrollInDiplomaCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(EnrollInDiplomaCommand command, CancellationToken cancellationToken)
    {
        await enrollmentRepo.AddAsync(new DiplomaEnrollment
        {
            DiplomaId = command.DiplomaId, StudentId = command.StudentId,
            EnrolledAt = DateTime.UtcNow, IsDeleted = false
        }, cancellationToken);
        return RequestResponse.Ok();
    }
}