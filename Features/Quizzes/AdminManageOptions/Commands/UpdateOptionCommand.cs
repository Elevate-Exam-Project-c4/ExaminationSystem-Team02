using Microsoft.EntityFrameworkCore;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Options;
using exam_system.Persistence.DataAccess;

using Results = global::exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminManageOptions.Commands
{
    public sealed record UpdateOptionCommand(
        Guid Id,
        string Text
    ) : ISerializableTransaction<Results.RequestResponse>;

    public class UpdateOptionCommandHandler
        : ITransactionHandler<UpdateOptionCommand,
            Results.RequestResponse>
    {
        private readonly IGenericRepository<Option> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateOptionCommandHandler(
            IGenericRepository<Option> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Results.RequestResponse> Handle(
            UpdateOptionCommand request,
            CancellationToken cancellationToken)
        {
            var text = request.Text.Trim();

            var option = await _repository.GetAll()
                .AsTracking()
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

            var isInUse = await _repository.GetAll()
                .AsNoTracking()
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
                    "An option linked to an active question cannot be updated.");
            }

            var exists = await _repository.GetAll()
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Id != request.Id &&
                    !x.IsDeleted &&
                    EF.Functions.Collate(
                        x.Text,
                        "Latin1_General_100_BIN2") == text,
                    cancellationToken);

            if (exists)
            {
                return Results.Error.Conflict(
                    "Option.DuplicateText",
                    "An option with the same text already exists.",
                    nameof(request.Text));
            }

            option.Text = text;
            option.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.CompleteAsync(cancellationToken);

            return Results.RequestResponse.Ok();
        }
    }
}