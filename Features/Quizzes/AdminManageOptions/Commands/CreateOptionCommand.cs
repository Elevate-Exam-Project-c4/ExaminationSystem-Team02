using MediatR;
using exam_system.Domain.Entities.Options;
using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

using Results = global::exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminManageOptions.Commands
{
    public record CreateOptionCommand(string Text)
        : IRequest<Results.RequestResponse<OptionDto>>;
    

    public class CreateOptionCommandHandler
        : IRequestHandler<CreateOptionCommand,
            Results.RequestResponse<OptionDto>>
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

        public async Task<Results.RequestResponse<OptionDto>> Handle(
        CreateOptionCommand request,
        CancellationToken cancellationToken)
        {
            var text = request.Text.Trim();

            var exists = await _repository.GetAllAsync()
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

            var now = DateTime.UtcNow;

            var option = new Option
            {
                Id = Guid.NewGuid(),
                Text = text,
                CreatedAt = now,
                UpdatedAt = now,
                IsDeleted = false
            };

            await _repository.AddAsync(option, cancellationToken);
            await _unitOfWork.CompleteAsync();

            var dto = new OptionDto
            {
                Id = option.Id,
                Text = option.Text,
                CreatedAt = option.CreatedAt,
                UpdatedAt = option.UpdatedAt,
                IsInUse = false
            };

            return Results.RequestResponse<OptionDto>.Ok(dto);
        }
    }
}
