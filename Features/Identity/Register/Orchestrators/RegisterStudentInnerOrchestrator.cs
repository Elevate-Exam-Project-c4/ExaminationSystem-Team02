using exam_system.Common.Messaging;
using exam_system.Features.Identity.OTP.Commands;
using exam_system.Features.Identity.Student.Commands;
using exam_system.Features.Shared.RequestResponseResult;
using MediatR;

namespace exam_system.Features.Identity.Register.Orchestrators;

public sealed record RegisterStudentInnerOrchestrator(
    string FullName,
    string Email,
    string Password,
    string PlainOtp) : ITransaction<RequestResponse>;


public sealed class RegisterStudentInnerOrchestratorHandler(
    IMediator mediator)
    : ITransactionHandler<RegisterStudentInnerOrchestrator, RequestResponse>
{
    public async Task<RequestResponse> Handle(RegisterStudentInnerOrchestrator request, CancellationToken cancellationToken)
    {
        var createStudentResult = await mediator.Send(new CreateStudentCommand(request.FullName, request.Email, request.Password), cancellationToken);

        if(!createStudentResult.Success)
            return createStudentResult.Errors.ToArray();

        var student = createStudentResult.Data;


        var persistOtpResult = await mediator.Send(
            new PersistVerificationOtpCommand(student.Id, student.Email, request.PlainOtp), cancellationToken);
        if(!persistOtpResult.Success)
            return persistOtpResult.Errors.ToArray();


        return RequestResponse.Ok();

    }
}