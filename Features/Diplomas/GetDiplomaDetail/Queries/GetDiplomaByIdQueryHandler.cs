using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries;

public sealed class GetDiplomaByIdQueryHandler
    : IRequestHandler<GetDiplomaByIdQuery, RequestResponse<DiplomaDetailsResponseDto?>>
{
    private readonly IGenericRepository<Diploma> _diplomaRepository;

    public GetDiplomaByIdQueryHandler(IGenericRepository<Diploma> diplomaRepository)
    {
        _diplomaRepository = diplomaRepository;
    }

    public async Task<RequestResponse<DiplomaDetailsResponseDto?>> Handle(
        GetDiplomaByIdQuery query,
        CancellationToken cancellationToken)
    {
        var diploma = await _diplomaRepository.GetAllAsync()
            .Where(d => d.Id == query.DiplomaId)
            .Select(d => new DiplomaDetailsResponseDto
            {
                Id = d.Id,
                Title = d.Title,
                Description = d.Description
            })
            .FirstOrDefaultAsync(cancellationToken);

        return diploma is null
            ? RequestResponse<DiplomaDetailsResponseDto?>.Fail(
                Error.NotFound("Diploma.NotFound", "Diploma not found."))
            : RequestResponse<DiplomaDetailsResponseDto?>.Ok(diploma);
    }
}
