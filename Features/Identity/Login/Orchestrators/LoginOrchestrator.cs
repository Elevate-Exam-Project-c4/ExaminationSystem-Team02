using exam_system.Common.Abstractions;
using exam_system.Common.Messaging;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.Login.DTOs;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Identity.Login.Orchestrators;

// make it Transcational Request fro incoming sprint that need to persist the Refresh token
public sealed record LoginOrchestrator(string Email, string Password)   
    : ICommand<RequestResponse<LoginResponseDto>>;


public sealed class LoginOrchestratorHandler( IMediator mediator)
: ICommandHandler<LoginOrchestrator, RequestResponse<LoginResponseDto>>
{
    public async Task<RequestResponse<LoginResponseDto>> Handle(
        LoginOrchestrator request, 
        CancellationToken cancellationToken)
    {
        var loginResult = await mediator.Send(new LoginCommand(
            request.Email, 
            request.Password), cancellationToken);
        if (!loginResult.Success)
            return loginResult.Errors.ToArray();

        var user = loginResult.Data;

        var recordSuccessSessionResult = await mediator.Send(new RecordSuccessfulLoginCommand(
            user.Id,
            user.Email,
            user.Role), cancellationToken);

        if (!recordSuccessSessionResult.Success)
            return recordSuccessSessionResult.Errors.ToArray();


        var successfulLoginRecord = recordSuccessSessionResult.Data;

        var loginDto = new LoginResponseDto(
            user.Id,
            user.Email,
            user.FullName,
            user.Role,
            successfulLoginRecord.AccessToken,
            successfulLoginRecord.AccessTokenExpirationDate,
            successfulLoginRecord.RefreshToken,
            successfulLoginRecord.RefreshTokenExpirationDate);

        return loginDto;
    }
}

