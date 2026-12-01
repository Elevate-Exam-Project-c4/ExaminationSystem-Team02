using exam_system.Domain.Entities.Options;
using exam_system.Features.Quizzes.AdminManageOptions.DTOs;
using exam_system.Persistence.DataAccess;
using exam_system.Features.Shared.Pagination;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Results = global::exam_system.Features.Shared.RequestResponseResult;

namespace exam_system.Features.Quizzes.AdminManageOptions.Queries
{
    public sealed record BrowseOptionsQuery(
        string? Search,
        int PageIndex = 1,
        int PageSize = 20
    ) : IRequest<Results.RequestResponse<PaginatedResult<OptionDto>>>;

    public class BrowseOptionsQueryHandler
        : IRequestHandler<BrowseOptionsQuery,
            Results.RequestResponse<PaginatedResult<OptionDto>>>
    {
        private readonly IGenericRepository<Option> _repository;

        public BrowseOptionsQueryHandler(
            IGenericRepository<Option> repository)
        {
            _repository = repository;
        }

        public async Task<Results.RequestResponse<PaginatedResult<OptionDto>>> Handle(
            BrowseOptionsQuery request,
            CancellationToken cancellationToken)
        {
            var query = _repository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                query = query.Where(x =>
                    EF.Functions.Collate(
                        x.Text,
                        "Latin1_General_100_BIN2"
                    ).Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(x => x.Text)
                .ThenBy(x => x.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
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
                .ToListAsync(cancellationToken);

            var result = new PaginatedResult<OptionDto>
            {
                Items = items,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };

            return Results.RequestResponse<PaginatedResult<OptionDto>>
                .Ok(result);
        }
    }
}
