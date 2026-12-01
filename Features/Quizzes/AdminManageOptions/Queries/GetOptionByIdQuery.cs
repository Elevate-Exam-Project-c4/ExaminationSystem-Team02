using MediatR;
using Microsoft.EntityFrameworkCore;
using exam_system.Domain.Entities.Attempts;
using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Persistence.DataAccess;

using Results = global::exam_system.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminManageOptions.Queries
{
    public sealed record GetOptionByIdQuery(Guid Id)
        : IRequest<Results.RequestResponse<OptionDto>>;

    public class GetOptionByIdQueryHandler
        : IRequestHandler<GetOptionByIdQuery,
            Results.RequestResponse<OptionDto>>
    {
        private readonly IGenericRepository<AnswerOption> _repository;

        public GetOptionByIdQueryHandler(
            IGenericRepository<AnswerOption> repository)
        {
            _repository = repository;
        }

        public async Task<Results.RequestResponse<OptionDto>> Handle(
            GetOptionByIdQuery request,
            CancellationToken cancellationToken)
        {
            var option = await _repository.GetAllAsync()
                .Where(x => x.Id == request.Id)
                .Select(x => new OptionDto
                {
                    Id = x.Id,
                    Text = x.Text,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,

                    IsInUse = x.QuestionOptions.Any(q =>
                        !q.IsDeleted &&
                        !q.Question.IsDeleted)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (option is null)
            {
                return Results.Error.NotFound(
                    "Option.NotFound",
                    "Option was not found.");
            }

            return Results.RequestResponse<OptionDto>.Ok(option);
        }
    }
}