using exam_system.Features.Analytics.GetAdminDashboard.Orchestrators;
using exam_system.Features.Analytics.GetAdminDashboard.ViewModels;
using exam_system.Features.Shared.BaseController;
using exam_system.Features.Shared.EndpointResponse;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Analytics.GetAdminDashboard.Controllers
{
    [Route("api/admin/dashboard")]
   // [Authorize(Roles = "Admin")]

    public class GetAdminDashboardEndpoint:ParentController
    {
        private readonly IMediator mediator;

        public GetAdminDashboardEndpoint(IMediator mediator) :base(mediator)
        {
            this.mediator = mediator;
        }
        [HttpGet]
        public async Task<EndpointResponse<AdminDashboardVM>> GetDashboard (CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
               new GetAdminDashboardOrchestrator(),
               cancellationToken);

            var response = ResultMapper.Map(
                result,
                dto => new AdminDashboardVM
                {
                    TotalRegisteredUsers = dto.TotalRegisteredUsers,
                    ActiveUsersToday = dto.ActiveUsersToday,
                    TotalDiplomas = dto.TotalDiplomas,
                    TotalQuizzes = dto.TotalQuizzes,
                    TotalAttempts = dto.TotalAttempts,
                    OverallPassRate = dto.OverallPassRate
                },
                successMessage: "Dashboard retrieved successfully.");

            Response.StatusCode = response.StatusCode;
            return response;


        }

    }
}
