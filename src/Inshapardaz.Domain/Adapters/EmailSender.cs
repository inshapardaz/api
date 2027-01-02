using System.Net.Mail;
using Inshapardaz.Domain.Adapters.Configuration;
using Microsoft.Extensions.Options;

namespace Inshapardaz.Domain.Adapters;

public class EmailSender(IOptions<Settings> appSettings, ISmtpClient smtpClient) : ISendEmail
{
    private readonly Settings _appSettings = appSettings.Value;

    public void Send(string to, string subject, string html, string from = null)
    {
        using var message = BuildMessage(to, subject, html, from);
        smtpClient.Send(_appSettings.Email.SmtpHost, _appSettings.Email.SmtpPort, _appSettings.Email.SmtpTls, _appSettings.Email.SmtpUser, _appSettings.Email.SmtpPass, message);
    }

    public async Task SendAsync(string to, string subject, string html, string from = null, CancellationToken cancellationToken = default(CancellationToken))
    {
        using var message = BuildMessage(to, subject, html, from);
        await smtpClient.SendAsync(_appSettings.Email.SmtpHost, _appSettings.Email.SmtpPort, _appSettings.Email.SmtpTls, _appSettings.Email.SmtpUser, _appSettings.Email.SmtpPass, message, cancellationToken);
    }

    private MailMessage BuildMessage(string to, string subject, string html, string from)
    {
        var message = new MailMessage
        {
            From = new MailAddress(from ?? _appSettings.Email.EmailFrom),
            Subject = subject,
            Body = html,
            IsBodyHtml = true
        };
        message.To.Add(to);
        return message;
    }
}
