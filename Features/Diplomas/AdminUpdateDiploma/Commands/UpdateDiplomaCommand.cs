using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Commands
{
    public record UpdateDiplomaCommand(Guid DiplomaId,string Title, string? Description) : IRequest<RequestResponse>;

    public class UpdateDiplomaCommandHandler : IRequestHandler<UpdateDiplomaCommand, RequestResponse>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepo;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDiplomaCommandHandler(IGenericRepository<Diploma> diplomaRepo, IUnitOfWork unitOfWork)
        {
            _diplomaRepo = diplomaRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse> Handle(UpdateDiplomaCommand command,CancellationToken cancellationToken)
        {
            var diploma = await _diplomaRepo.GetByIdAsync(command.DiplomaId,cancellationToken);
            if(diploma is null || diploma.IsDeleted)
            {
                return RequestResponse.Fail(
                    Error.NotFound(
                        "Diploma.NotFound",
                        "Diploma was not found."));
            }
            diploma.Title = command.Title;
            diploma.Description = command.Description;
            diploma.UpdatedAt = DateTime.UtcNow;

            var result = await _unitOfWork.CompleteAsync();
            if(result==0)
            {
                return RequestResponse.Fail(
                    Error.Unexpected(
                        "Diploma.UpdateFailure",
                        "Diploma can't be updated"));
            }
            return RequestResponse.Ok();
        }
    }
}
