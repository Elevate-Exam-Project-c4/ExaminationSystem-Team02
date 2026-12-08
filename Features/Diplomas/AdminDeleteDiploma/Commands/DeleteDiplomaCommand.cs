using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Commands
{
    public record DeleteDiplomaCommand(Guid Id) : IRequest<RequestResponse>;


    public class DeleteDiplomaCommandHandler : IRequestHandler<DeleteDiplomaCommand,RequestResponse>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepo;
        private readonly IGenericRepository<DiplomaEnrollment> _diplomaEnrollmentsRepo;

        private readonly IUnitOfWork _unitOfWork;

        public DeleteDiplomaCommandHandler(IGenericRepository<Diploma> diplomaRepo, IUnitOfWork unitOfWork, IGenericRepository<DiplomaEnrollment> diplomaEnrollmentsRepo)
        {
            _diplomaRepo = diplomaRepo;
            _unitOfWork = unitOfWork;
            _diplomaEnrollmentsRepo = diplomaEnrollmentsRepo;
        }

        public async Task<RequestResponse> Handle(DeleteDiplomaCommand command, CancellationToken cancellationToken) 
        {
            var diploma = await _diplomaRepo.GetByIdAsync(command.Id, cancellationToken);

            if (diploma is null || diploma.IsDeleted)
            {
                return RequestResponse.Fail(
                    Error.NotFound(
                        "Diploma.NotFound",
                        "Diploma was not found."));
            }

            var enrollments = await _diplomaEnrollmentsRepo
                .GetAll()
                .AnyAsync(
                    e => e.DiplomaId == command.Id && !e.IsDeleted,
                    cancellationToken);
            if (enrollments)
            {
                return RequestResponse.Fail(
                    Error.Conflict(
                        "Diploma.EnrolledStudents",
                        "Diploma Can't be deleted, There are students enrolled in it"));
            }
            
            diploma.IsDeleted = true;
            diploma.DeletedAt = DateTime.UtcNow;

            var result = await _unitOfWork.CompleteAsync();

            if (result == 0)
            {
                return RequestResponse.Fail(
                    Error.Unexpected(
                        "Diploma.DeletetionFailure",
                        "Diploma can't be deleted"));
            }
            return RequestResponse.Ok();
        }
    }
}
