namespace exam_system.Common.Abstractions
{
    public interface IEmailService
    {
        Task SendAsync(
            string recipient,
            string subject,
            string body,
            CancellationToken cancellationToken);
    }
}
