using MediatR;
using Microsoft.EntityFrameworkCore;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Persistence.DataAccess;

using Results = global::exam_system.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminManageOptions.Commands
{
    public sealed record UpdateOptionCommand(
        Guid Id,
        string Text
    ) : IRequest<Results.RequestResponse<OptionDto>>;

    public class UpdateOptionCommandHandler
        : IRequestHandler<UpdateOptionCommand,
            Results.RequestResponse<OptionDto>>
    {
        private readonly IGenericRepository<AnswerOption> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateOptionCommandHandler(
            IGenericRepository<AnswerOption> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Results.RequestResponse<OptionDto>> Handle(
            UpdateOptionCommand request,
            CancellationToken cancellationToken)
        {
            var text = request.Text.Trim();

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
                    "An option linked to an active question cannot be updated.");
            }

            var exists = await _repository.GetAllAsync()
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