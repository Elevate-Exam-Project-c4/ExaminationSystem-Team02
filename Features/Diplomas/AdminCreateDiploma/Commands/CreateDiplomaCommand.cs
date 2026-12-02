using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Commands
{
    public record CreateDiplomaCommand(string Title, string? Description) : IRequest<RequestResponse>;


    public class CreateDiplomaCommandHandler : IRequestHandler<CreateDiplomaCommand,RequestResponse>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepo;
        private readonly IUnitOfWork _unitOfWork;
        public CreateDiplomaCommandHandler(IGenericRepository<Diploma> diplomaRepo, IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _diplomaRepo = diplomaRepo;
        }

        public async Task<RequestResponse> Handle(CreateDiplomaCommand command,CancellationToken cancellationToken)
        {
            var newDiploma = new Diploma
            {
                Title = command.Title,
                Description = command.Description,
                CreatedAt = DateTime.UtcNow
            };
            await _diplomaRepo.AddAsync(newDiploma,cancellationToken);
            var result = await _unitOfWork.CompleteAsync();

            if (result == 0)
                return RequestResponse.Fail(Error.Unexpected("Diploma.CreationFailure","Diploma can't be created"));


            return RequestResponse.Ok();
        }
    }
}
