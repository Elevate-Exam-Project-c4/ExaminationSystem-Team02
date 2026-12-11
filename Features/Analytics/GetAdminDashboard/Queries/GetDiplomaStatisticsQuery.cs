using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetAdminDashboard.Queries
{
    public sealed record GetDiplomaStatisticsQuery
    : IQuery<RequestResponse<int>>;
    public sealed class GetDiplomaStatisticsQueryHandler : IQueryHandler<GetDiplomaStatisticsQuery, RequestResponse<int>>
    {
        private readonly IGenericRepository<Diploma> repository;

        public GetDiplomaStatisticsQueryHandler( IGenericRepository<Diploma> repository)
        {
            this.repository = repository;
        }
        public async  Task<RequestResponse<int>> Handle(GetDiplomaStatisticsQuery request, CancellationToken cancellationToken)
        {
            var Diplomas = repository.GetAll();
            var totalDiplomas = await Diplomas.CountAsync(x => !x.IsDeleted , cancellationToken);
            return RequestResponse<int>.Ok(totalDiplomas);
        }
    }
}
