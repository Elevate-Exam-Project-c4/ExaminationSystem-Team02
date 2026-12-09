using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Commands;

public record DeleteDiplomaCommand(Guid Id) : ISerializableTransaction<RequestResponse>;

public class DeleteDiplomaCommandHandler(IGenericRepository<Diploma> diplomaRepo)
    : IRequestHandler<DeleteDiplomaCommand, RequestResponse>
{
    public async Task<RequestResponse> Handle(DeleteDiplomaCommand command, CancellationToken cancellationToken)
    {
        var diploma = await diplomaRepo.GetAll()
            .FirstOrDefaultAsync(d => d.Id == command.Id && !d.IsDeleted, cancellationToken);
        if (diploma is null)
            return RequestResponse.Fail(Error.NotFound("Diploma.NotFound", "Diploma was not found."));

        var hasEnrollments = await diplomaRepo.GetAll().AnyAsync(d => d.Id == command.Id
            && d.StudentDiplomaEnrollments.Any(e => !e.IsDeleted), cancellationToken);
        if (hasEnrollments)
            return RequestResponse.Fail(Error.Conflict("Diploma.EnrolledStudents", "Diploma cannot be deleted while students are enrolled."));

        diploma.IsDeleted = true;
        diploma.DeletedAt = DateTime.UtcNow;
        diploma.UpdatedAt = diploma.DeletedAt.Value;
        return RequestResponse.Ok();
    }
}