using exam_system.Common.Abstractions;
using exam_system.Common.Enums.User;
using exam_system.Common.Messaging;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Login.DTOs;
using exam_system.Features.Identity.Login.Errors;
using exam_system.Features.Shared.RequestResponseResult;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.Login.Commands;

public sealed record RecordSuccessfulLoginCommand(
    Guid Id,
    string Email,
    UserTypes Role) : ICommand<RequestResponse<SuccessfulLoginRecordDto>>;

public sealed class RecordSuccessfullLoginCommandHandler(
    UserManager<ApplicationUser> userManager,
    IJwtService jwtService)
: ICommandHandler<RecordSuccessfulLoginCommand, RequestResponse<SuccessfulLoginRecordDto>>
{
    public async Task<RequestResponse<SuccessfulLoginRecordDto>> Handle(
        RecordSuccessfulLoginCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.Id.ToString());
        if (user is null)
            return Error.NotFound("User.NotFound", "user is not found.");


        if (user.AccessFailedCount > 0)
        {
            var result = await userManager.ResetAccessFailedCountAsync(user);
            if (!result.Succeeded)
                return result.Errors
                    .Select(error => Error.Unexpected(error.Code, error.Description))
                    .FirstOrDefault()!;
        }
        var accessTokenTuble = jwtService.GenerateAccessToken(request.Id, request.Email, request.Role.ToString());
        var refreshTokenTuble = jwtService.GenerateRefreshToken();

        user.LastActivityAt = DateTime.UtcNow;
        return new SuccessfulLoginRecordDto(
            accessTokenTuble.token,
            accessTokenTuble.expiresAt,
            refreshTokenTuble.value,
            refreshTokenTuble.expiresAt);
    }
}