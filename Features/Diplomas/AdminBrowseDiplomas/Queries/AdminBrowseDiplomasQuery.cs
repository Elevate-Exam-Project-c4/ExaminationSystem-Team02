using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOs;
using exam_system.Features.Shared.Pagination;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries
{
    public record AdminBrowseDiplomasQuery(int PageIndex = 1,int PageSize = 10) : IRequest<RequestResponse<PaginatedResult<AdminBrowseDiplomasDto>>>;

    public class AdminBrowseDiplomasQueryHandler : IRequestHandler<AdminBrowseDiplomasQuery, RequestResponse<PaginatedResult<AdminBrowseDiplomasDto>>>
    {
        private readonly IGenericRepository<Diploma> _diplomaRepo;

        public AdminBrowseDiplomasQueryHandler(IGenericRepository<Diploma> diplomaRepo)
        {
            _diplomaRepo = diplomaRepo;
        }

        public async Task<RequestResponse<PaginatedResult<AdminBrowseDiplomasDto>>> Handle(AdminBrowseDiplomasQuery query,CancellationToken cancellationToken)
        {
            var diplomas = _diplomaRepo.GetAll()
                .AsNoTracking();
            var diplomasCount = await diplomas.CountAsync(cancellationToken);

            var items = await diplomas
                .OrderBy(d => d.Id)
                .Skip((query.PageIndex - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(d => new AdminBrowseDiplomasDto
                {
                    Id = d.Id,
                    Title = d.Title,
                    Description = d.Description,
                    TotalQuizzes = d.Quizzes.Count(q => !q.IsDeleted),
                    PublishedQuizzes = d.Quizzes.Count(q => q.Status == QuizStatus.Published),
                    ActiveEnrollments = d.StudentDiplomaEnrollments.Count(e => !e.IsDeleted),
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt,
                    IsDeleted = d.IsDeleted
                }
                ).ToListAsync(cancellationToken);

            var paginatedResult =  new PaginatedResult<AdminBrowseDiplomasDto>
            {
                Items = items,
                PageIndex = query.PageIndex,
                PageSize = query.PageSize,
                TotalCount = diplomasCount
            };

            return RequestResponse<PaginatedResult<AdminBrowseDiplomasDto>>.Ok(paginatedResult);
        }
    }
}
