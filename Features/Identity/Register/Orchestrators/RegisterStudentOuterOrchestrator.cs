using exam_system.Common.Helpers;
using exam_system.Features.Identity.VerifyEmailOtp.Commands;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Identity.Register.Orchestrators;

public sealed record RegisterStudentOuterOrchestrator(string FullName, string Email, string Password)
    : IRequest<RequestResponse>;


// its responsible to send the verification email to the user after registration and persist the otp in the database
// and out of the database transcation scope so if the eamil fail the student and otp still persisted in the database
public sealed class RegisterStudentOuterOrchestratorHandler(
    IMediator mediator)
    : IRequestHandler<RegisterStudentOuterOrchestrator, RequestResponse>
{
    public async Task<RequestResponse> Handle(
        RegisterStudentOuterOrchestrator request, 
        CancellationToken cancellationToken)
    {
        string plainOtp = OtpGenerator.Generate();

        var orchestratorResult = await mediator.Send(
            new RegisterStudentInnerOrchestrator(
                request.FullName, 
                request.Email, 
                request.Password, 
                plainOtp), cancellationToken);

        if (!orchestratorResult.Success)
            return orchestratorResult.Errors.ToArray();

        // now if the email fail the student and the otp still persisted in the database
        var deliverEmailResult = await mediator.Send(
            new DeliverVerificationEmail(request.Email, plainOtp), cancellationToken);
        if(!deliverEmailResult.Success)
            return deliverEmailResult.Errors.ToArray();

        return RequestResponse.Ok();
    }
}