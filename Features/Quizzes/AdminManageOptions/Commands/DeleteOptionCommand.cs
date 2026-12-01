using MediatR;
using Microsoft.EntityFrameworkCore;
using exam_system.Domain.Entities.Attempts;
using exam_system.Persistence.DataAccess;

using Results = global::exam_system.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminManageOptions.Commands
{
    public sealed record DeleteOptionCommand(Guid Id)
        : IRequest<Results.RequestResponse>;

    public class DeleteOptionCommandHandler
        : IRequestHandler<DeleteOptionCommand, Results.RequestResponse>
    {
        private readonly IGenericRepository<AnswerOption> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteOptionCommandHandler(
            IGenericRepository<AnswerOption> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Results.RequestResponse> Handle(
            DeleteOptionCommand request,
            CancellationToken cancellationToken)
        {
            var option = await _repository
                .GetAllAsync(withNoTracking: false)
                .FirstOrDefaultAsync(x =>
                    x.Id == request.Id &&
                    !x.IsDeleted,
                    cancellationToken);

            if (option is null)
            {
                return Results.Error.NotFound(
                    "Option.NotFound",
                    "Option was not found.");
            }

            var isInUse = await _repository.GetAllAsync()
                .AnyAsync(x =>
                    x.Id == request.Id &&
                    x.QuestionOptions.Any(q =>
                        !q.IsDeleted &&
                        !q.Question.IsDeleted),
                    cancellationToken);

            if (isInUse)
            {
                return Results.Error.Conflict(
                    "Option.InUse",
                    "An option linked to an active question cannot be deleted.");
            }

            var now = DateTime.UtcNow;

            option.DeletedAt = now;
            option.UpdatedAt = now;

            _repository.Delete(option);

            await _unitOfWork.CompleteAsync();

            return Results.RequestResponse.Ok();
        }
    }
}