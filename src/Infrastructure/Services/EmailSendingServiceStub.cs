using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

// Stub: logs the e-mail instead of sending it.
public class EmailSendingServiceStub(ILogger<EmailSendingServiceStub> logger) : IEmailSendingService
{
    public Task SendEmailAsync(string subject, string body, CancellationToken cancellationToken)
    {
        logger.LogInformation("E-mail sent. Subject: {Subject}. Body: {Body}", subject, body);
        return Task.CompletedTask;
    }
}
