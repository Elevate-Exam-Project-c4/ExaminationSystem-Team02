using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Queries
{
    public sealed record class GetDiplomaByIdQuery(Guid DiplomaId) :
        IRequest<RequestResponse<DiplomaDetailsResponseDto?>>;

}
