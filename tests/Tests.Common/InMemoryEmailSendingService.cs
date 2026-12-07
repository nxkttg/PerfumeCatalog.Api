using System.Collections.Concurrent;
using Application.Common.Interfaces;

namespace Tests.Common;

public record SentEmail(string Subject, string Body);

public class InMemoryEmailSendingService : IEmailSendingService
{
    private readonly ConcurrentQueue<SentEmail> _emails = new();

    public IReadOnlyCollection<SentEmail> SentEmails => _emails.ToArray();

    public Task SendEmailAsync(string subject, string body, CancellationToken cancellationToken)
    {
        _emails.Enqueue(new SentEmail(subject, body));
        return Task.CompletedTask;
    }
}
