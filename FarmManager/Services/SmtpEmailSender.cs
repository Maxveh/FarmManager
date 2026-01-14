using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using FarmManager.Models;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;

namespace FarmManager.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly EmailSettings _emailSettings;

        public SmtpEmailSender(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value ?? throw new ArgumentNullException(nameof(emailSettings));
        }

        public async System.Threading.Tasks.Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            using var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
            {
                EnableSsl = _emailSettings.UseSsl,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword)
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                Subject = subject,
                Body = htmlMessage,
                IsBodyHtml = true
            };
            mailMessage.To.Add(email);

            try
            {
                await client.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new InvalidOperationException("Failed to send email", ex);
            }
        }
    }

    public class EmailSettings
    {
        public string SmtpServer { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUsername { get; set; }
        public string SmtpPassword { get; set; }
        public string SenderEmail { get; set; }
        public string SenderName { get; set; }
        public bool UseSsl { get; set; }
    }

    public class EmailService
    {
        private readonly IEmailSender _emailSender;

        public EmailService(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public async System.Threading.Tasks.Task SendTicketEmail(string email, Event @event, string qrCodePath, string baseUrl)
        {
            string subject = $"Your Ticket for {@event.Title}";
            string qrCodeUrl = $"{baseUrl}/qrcodes/{qrCodePath}";
            string body = $@"
            <h1>Your Ticket</h1>
            <p>Event: {@event.Title}</p>
            <p>Date: {@event.StartDateTime}</p>
            <p>Location: {@event.Location}</p>
            <img src='{qrCodeUrl}' alt='Ticket QR Code' />
            <p>Please present this QR code at the event entrance.</p>";

            await _emailSender.SendEmailAsync(email, subject, body);
        }
    }
}