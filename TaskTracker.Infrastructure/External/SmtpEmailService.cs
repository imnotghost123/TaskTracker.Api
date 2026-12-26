using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Application.Common.Interfaces.MessageQueue;

namespace TaskTracker.Infrastructure.External
{
    public class SmtpEmailService(IConfiguration config) : IEmailService
    {
        public async Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken)
        {
            //var message = new MimeMessage();
            //message.From.Add(MailboxAddress.Parse(config["Smtp:From"]!));
            //message.To.Add(MailboxAddress.Parse(to));
            //message.Subject = subject;
            //message.Body = new TextPart("plain") { Text = body };

            //using var smtp = new SmtpClient();
            //await smtp.ConnectAsync(config["Smtp:Host"], int.Parse(config["Smtp:Port"]!),
            //    SecureSocketOptions.StartTls, cancellationToken);
            //await smtp.AuthenticateAsync(config["Smtp:Username"], config["Smtp:Password"], cancellationToken);
            //await smtp.SendAsync(message, cancellationToken);
            //await smtp.DisconnectAsync(true, cancellationToken);
        }
    }
}
