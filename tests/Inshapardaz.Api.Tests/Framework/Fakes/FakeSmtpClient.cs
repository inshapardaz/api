using System.Net.Mail;
using FluentAssertions;
using Inshapardaz.Api.Tests.Framework.Asserts;
using Inshapardaz.Domain.Adapters;

namespace Inshapardaz.Api.Tests.Framework.Fakes
{
    public class FakeSmtpClient : ISmtpClient
    {
        public class EmailMessage(MailMessage message)
        {
            public string From { get; private set; } = message.From?.ToString();
            public string To { get; private set; } = message.To.First().ToString();
            public string Subject { get; private set; } = message.Subject;
            public string Body { get; private set; } = message.Body;
        }

        internal void AssertNoEmailSent() => EmailsSent.Should().BeEmpty();

        public List<EmailMessage> EmailsSent = new List<EmailMessage>();

        internal EmailAssert AssertEmailSentTo(string adminEmail)
        {
            var sentEmail = EmailsSent.FirstOrDefault(e => e.To == adminEmail);
            sentEmail.Should().NotBeNull($"Email is not sent to ${adminEmail}");
            return new EmailAssert(sentEmail);
        }

        public void Send(string host, int port, bool enableSsl, string user, string password, MailMessage message)
        {
            EmailsSent.Add(new EmailMessage(message));
        }

        public Task SendAsync(string host, int port, bool enableSsl, string user, string password, MailMessage message, CancellationToken cancellationToken = default)
        {
            EmailsSent.Add(new EmailMessage(message));
            return Task.CompletedTask;
        }
    }
}
