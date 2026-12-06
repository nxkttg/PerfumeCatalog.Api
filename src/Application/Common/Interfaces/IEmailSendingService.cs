namespace Application.Common.Interfaces;

public interface IEmailSendingService
{
    Task SendEmailAsync(string subject, string body, CancellationToken cancellationToken);
}
