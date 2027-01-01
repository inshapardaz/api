using System.Net;
using System.Net.Mail;

namespace Inshapardaz.Domain.Adapters;

public class SmtpClientAdapter : ISmtpClient
{
    public void Send(string host, int port, bool enableSsl, string user, string password, MailMessage message)
    {
        using var client = CreateClient(host, port, enableSsl, user, password);
        client.Send(message);
    }

    public async Task SendAsync(string host, int port, bool enableSsl, string user, string password, MailMessage message, CancellationToken cancellationToken = default)
    {
        using var client = CreateClient(host, port, enableSsl, user, password);
        await client.SendMailAsync(message, cancellationToken);
    }

    private static System.Net.Mail.SmtpClient CreateClient(string host, int port, bool enableSsl, string user, string password)
    {
        var client = new System.Net.Mail.SmtpClient(host, port) { EnableSsl = enableSsl };
        if (!string.IsNullOrWhiteSpace(user))
        {
            client.Credentials = new NetworkCredential(user, password);
        }
        return client;
    }
}
