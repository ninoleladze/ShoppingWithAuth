using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace ShoppingWithAuth.Common
{
    public class SmtpService
    {
        private readonly IConfiguration _config;

        public SmtpService(IConfiguration config)
        {
            _config = config;
        }

        public void SendEmail(string subject, string body, string email)
        {
            var senderEmail = _config["Smtp:Email"];
            var senderPassword = _config["Smtp:Password"];
            var host = _config["Smtp:Host"];
            var port = int.Parse(_config["Smtp:Port"] ?? "587");

            using var mail = new MailMessage();
            mail.From = new MailAddress(senderEmail!, "Shopping App");
            mail.Subject = subject;
            mail.To.Add(email);
            mail.Body = body;
            mail.IsBodyHtml = true;

            var smtpClient = new SmtpClient(host)
            {
                Port = port,
                EnableSsl = true,
                Credentials = new NetworkCredential(senderEmail, senderPassword),
            };

            smtpClient.Send(mail);
        }
    }
}