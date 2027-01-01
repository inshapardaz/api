using System.Net.Mail;

namespace Inshapardaz.Domain.Adapters;

public interface ISmtpClient
{
    void Send(string host, int port, bool enableSsl, string user, string password, MailMessage message);

    Task SendAsync(string host, int port, bool enableSsl, string user, string password, MailMessage message, CancellationToken cancellationToken = default);
}
