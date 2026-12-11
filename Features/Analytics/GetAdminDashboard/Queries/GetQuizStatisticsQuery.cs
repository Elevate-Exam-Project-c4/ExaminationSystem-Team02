using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Features.Shared.RequestResponseResult;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Analytics.GetAdminDashboard.Queries
{
    public sealed record GetQuizStatisticsQuery : IQuery<RequestResponse<int>>;
    public sealed class GetQuizStatisticsQueryHandler : IQueryHandler<GetQuizStatisticsQuery, RequestResponse<int>>
    {
        private readonly IGenericRepository<Quiz> repository;

        public GetQuizStatisticsQueryHandler(IGenericRepository<Quiz> repository)
        {
            this.repository = repository;
        }
        public async Task<RequestResponse<int>> Handle(GetQuizStatisticsQuery request, CancellationToken cancellationToken)
        {
            var quizzes = repository.GetAll();
            var TotalQuizzes = await quizzes.CountAsync(
                x => !x.IsDeleted && !x.Diploma.IsDeleted, cancellationToken
                );
            return RequestResponse<int>.Ok(TotalQuizzes);
        }
    }

}
