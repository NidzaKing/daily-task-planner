using System.Net;
using System.Net.Mail;
using DailyTaskPlanner.Business.Services.Interfaces;
using DailyTaskPlanner.Business.Settings;
using Microsoft.Extensions.Options;

namespace DailyTaskPlanner.Business.Services;

public sealed class EmailService(IOptions<EmailSettings> options) : IEmailService
{
    public async Task SendEmailAsync(string recipient, string subject, string body)
    {
        EmailSettings settings = options.Value;

        if (string.IsNullOrWhiteSpace(settings.SenderEmail) ||
            string.IsNullOrWhiteSpace(settings.SenderPassword))
        {
            throw new InvalidOperationException(
                "Email sending is not configured. Set Email:SenderEmail and Email:SenderPassword.");
        }

        using var client = new SmtpClient(settings.Host, settings.Port)
        {
            Credentials = new NetworkCredential(settings.SenderEmail, settings.SenderPassword),
            EnableSsl = true
        };

        using var message = new MailMessage(settings.SenderEmail, recipient, subject, body);
        await client.SendMailAsync(message);
    }
}