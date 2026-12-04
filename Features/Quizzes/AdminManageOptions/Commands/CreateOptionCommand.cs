using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Options;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

using Results = global::exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminManageOptions.Commands
{
    public record CreateOptionCommand(string Text)
        : ISerializableTransaction<Results.RequestResponse<Guid>>;

    public class CreateOptionCommandHandler
        : ITransactionHandler<CreateOptionCommand,
            Results.RequestResponse<Guid>>
    {
        private readonly IGenericRepository<Option> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateOptionCommandHandler(
            IGenericRepository<Option> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Results.RequestResponse<Guid>> Handle(
            CreateOptionCommand request,
            CancellationToken cancellationToken)
        {
            var text = request.Text.Trim();

            var exists = await _repository.GetAll()
                .AsNoTracking()
                .AnyAsync(
                    x => !x.IsDeleted &&
                         EF.Functions.Collate(
                             x.Text,
                             "Latin1_General_100_BIN2"
                         ) == text,
                    cancellationToken);

            if (exists)
            {
                return Results.Error.Conflict(
                    "Option.DuplicateText",
                    "An option with the same text already exists.",
                    nameof(request.Text));
            }

            var option = new Option
            {
                Text = text,
                IsDeleted = false
            };

            await _repository.AddAsync(
                option,
                cancellationToken);

            await _unitOfWork.CompleteAsync(
                cancellationToken);

            return Results.RequestResponse<Guid>.Ok(option.Id);
        }
    }
}