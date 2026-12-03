using System;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Organisation.IntegrationLayer;

namespace Organisation.ServiceLayer
{
   public class EmailService
    {
        private static log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly EmailSettings emailSettings;

        public EmailService()
        {
            emailSettings = OrganisationRegistryProperties.AppSettings.EmailSettings;
        }

        public void Send(long ouCount, long userCount)
        {
            if (!emailSettings.Enabled)
            {
                log.Info("Email settings not enabled - not sending email");
                return;
            }

            try
            {
                var message = BuildMessage(ouCount, userCount);

                using var client = CreateClient();

                client.Connect(emailSettings.Host, emailSettings.Port, SecureSocketOptions.Auto);
                client.Authenticate(emailSettings.Username, emailSettings.Password);
                client.Send(message);
                client.Disconnect(quit: true);

                log.InfoFormat("Email sent to {0}, subject: '{1}'", emailSettings.Recipient, emailSettings.Subject);
            }
            catch (Exception ex)
            {
                log.Error($"Failed to send email to {emailSettings.Recipient}", ex);
                throw;
            }
        }

        private SmtpClient CreateClient() => new SmtpClient { Timeout = 30000 };

        private MimeMessage BuildMessage(long ouCount, long userCount)
        {
            if (!MailboxAddress.TryParse(emailSettings.Recipient, out var to) || !to.Address.Contains('@'))
            {
                throw new ArgumentException($"Invalid recipient address: '{emailSettings.Recipient}'.", nameof(emailSettings.Recipient));
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(emailSettings.FromName, emailSettings.FromAddress));
            message.To.Add(to);
            message.Subject = emailSettings.Subject.Replace("{dato}", DateTime.Now.ToString("yyyy-MM-dd"));

            var content = emailSettings.Body.Replace("{ouCount}", "" + ouCount).Replace("{userCount}", "" + userCount);

            var body = new BodyBuilder();
            body.HtmlBody = content;

            message.Body = body.ToMessageBody();

            return message;
        }
    }
}