using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using FluentEmail.Core;
using FluentEmail.Smtp;

namespace Flow.Launcher.Plugin.Inbox
{
    public class EmailService
    {
        private readonly Settings _settings;

        public EmailService(Settings settings)
        {
            _settings = settings;
        }

        public async Task SendEmailAsync(string content)
        {
            if (string.IsNullOrWhiteSpace(_settings.SmtpHost) || string.IsNullOrWhiteSpace(_settings.FromEmail) || string.IsNullOrWhiteSpace(_settings.ToEmail))
            {
                throw new Exception("SMTP settings are not configured.");
            }

            var sender = new SmtpSender(() => new SmtpClient(_settings.SmtpHost)
            {
                Port = _settings.SmtpPort,
                Credentials = new NetworkCredential(_settings.SmtpUsername, _settings.SmtpPassword),
                EnableSsl = _settings.EnableSsl
            });

            Email.DefaultSender = sender;

            var subject = SubjectProcessor.Process(content);

            var email = Email
                .From(_settings.FromEmail)
                .To(_settings.ToEmail)
                .Subject(subject)
                .Body(content); // Plain text for now, could be liquid template if complex

            await email.SendAsync();
        }
    }
}
