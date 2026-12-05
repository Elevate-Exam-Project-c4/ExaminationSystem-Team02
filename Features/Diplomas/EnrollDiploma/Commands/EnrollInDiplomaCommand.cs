using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace exam_system.Features.Diplomas.EnrollDiploma.Commands
{
    public record EnrollInDiplomaCommand(Guid StudentId,Guid DiplomaId) : IRequest<RequestResponse>;

    public class EnrollInDiplomaCommandHandler : IRequestHandler<EnrollInDiplomaCommand,RequestResponse>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepo;
        private readonly IGenericRepository<DiplomaEnrollment> _enrollmentRepo;
        private readonly IUnitOfWork _unitOfWork;

        public EnrollInDiplomaCommandHandler(IGenericRepository<Diploma> diplomaRepo, IGenericRepository<DiplomaEnrollment> enrollmentRepo, IUnitOfWork unitOfWork)
        {
            _diplomaRepo = diplomaRepo;
            _enrollmentRepo = enrollmentRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse> Handle(EnrollInDiplomaCommand command,CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(
               IsolationLevel.Serializable,
               cancellationToken);
            try
            {
                var enrollmentExist = await _enrollmentRepo.GetAll().AnyAsync(e => e.StudentId == command.StudentId
            && e.DiplomaId == command.DiplomaId
            && !e.IsDeleted,
            cancellationToken);

                if (enrollmentExist)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);

                    return RequestResponse.Fail(Error.Conflict("Diploma.ExistingStudent", "Student is Already enrolled in this diploma"));
                }

                var diploma = await _diplomaRepo.GetAll().FirstOrDefaultAsync(d => d.Id == command.DiplomaId && !d.IsDeleted, cancellationToken);
                if (diploma is null)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);

                    return RequestResponse.Fail(Error.NotFound("Diploma.InvalidDiploma", "Diploma Is not found"));
                }

                var validDiploma = await _diplomaRepo.GetAll().AnyAsync(d => d.Quizzes.Any(q =>
                                     q.Status == QuizStatus.Published &&
                                    d.Id == command.DiplomaId &&
                                    !q.IsDeleted
                                    ),
                                    cancellationToken);

                if (!validDiploma)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);

                    return RequestResponse.Fail(Error.Validation("Diploma.NoPuplishedQuizes", "Diploma has no Puplished Quizes"));
                }
                    

                var newEnrollment = new DiplomaEnrollment
                {
                    CreatedAt = DateTime.UtcNow,
                    DiplomaId = command.DiplomaId,
                    EnrolledAt = DateTime.UtcNow,
                    StudentId = command.StudentId,
                    IsDeleted = false,
                };

                await _enrollmentRepo.AddAsync(newEnrollment, cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitAsync(cancellationToken);

                return RequestResponse.Ok();
            }
            catch
            {
                await _unitOfWork.RollbackAsync(cancellationToken);
                throw;
            }

        }
    }
}
