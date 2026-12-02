using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries;

/// <summary>Soft-deleted diplomas are hidden by the global query filter, so they surface as NotFound.</summary>
public sealed record GetVisibleDiplomaQuery(Guid DiplomaId)
    : IRequest<RequestResponse<VisibleDiplomaDto>>;

public sealed class GetVisibleDiplomaQueryHandler(IGenericRepository<Diploma> diplomas)
    : IRequestHandler<GetVisibleDiplomaQuery, RequestResponse<VisibleDiplomaDto>>
{
    public async Task<RequestResponse<VisibleDiplomaDto>> Handle(
        GetVisibleDiplomaQuery request,
        CancellationToken cancellationToken)
    {
        var diploma = await diplomas.GetAllAsync()
            .Where(d => d.Id == request.DiplomaId)
            .Select(d => new VisibleDiplomaDto(d.Id, d.Title, d.Description))
            .SingleOrDefaultAsync(cancellationToken);

        return diploma is null
            ? RequestResponse<VisibleDiplomaDto>.Fail(
                Error.NotFound("Diploma.NotFound", "Diploma was not found."))
            : RequestResponse<VisibleDiplomaDto>.Ok(diploma);
    }
}
