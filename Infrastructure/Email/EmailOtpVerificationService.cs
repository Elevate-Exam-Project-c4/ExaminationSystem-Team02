using exam_system.Common.Abstractions;
using exam_system.Infrastructure.Security;
using Microsoft.Extensions.Options;

namespace exam_system.Infrastructure.Email
{
    public class EmailOtpVerificationService (
        IEmailService emailService,
        IOptions<OtpOptions> options
        ) : IEmailOtpVerificationService
    {
        public async Task SendOtpAsync(string email, string otp, CancellationToken cancellationToken)
        {
            var subject = "Exam System - Email Verification";

            var body = $"""
            <h2>Verify Your Email</h2>

            <p>Your verification code is:</p>

            <h1>{otp}</h1>

            <p>This code expires in {options.Value.ExpirationMinutes} minutes.</p>

            <p>If you didn't request this code, ignore this email.</p>
            """;
                
            await emailService.SendAsync(
                    email,
                    subject,
                    body,
                    cancellationToken);

        }
    }
}
