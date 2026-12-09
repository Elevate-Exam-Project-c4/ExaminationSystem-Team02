using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Shared.RequestResponseResult;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.Student.Queries;

public sealed record IsEmailExistQuery(string Email) : IQuery<RequestResponse<bool>>;


public sealed class IsEmailExistQueryHandler(
    UserManager<ApplicationUser> userManager)
    : IQueryHandler<IsEmailExistQuery, RequestResponse<bool>>
{
    public async Task<RequestResponse<bool>> Handle(IsEmailExistQuery request, CancellationToken cancellationToken)
    {
        var isDuplicateEmail = await userManager.Users
            .AnyAsync(u => u.NormalizedEmail == userManager.NormalizeEmail(request.Email.Trim()), cancellationToken);
        return isDuplicateEmail;
    }
}