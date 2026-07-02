using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace SFTP
{
    public class EmailService
    {
        private readonly string host;
        private readonly int port;
        private readonly string email;
        private readonly string password;
        private readonly SmtpClient smtpClient;

        public EmailService()
        {
            password = "cpjn swhx delv guyu";
            email = "t08204163@gmail.com";
            host = "smtp.gmail.com";
            port = 587;

            smtpClient = new SmtpClient(host, port);
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Credentials = new NetworkCredential(email, password);

            smtpClient.EnableSsl = true;
        }

        public void SendTextMessage()
        {
            var body = File.ReadAllText(@"C:\Users\cride\source\repos\NP\SFTP\Bodytext.txt");
            var message = new MailMessage(email, "rasputinillya08@gmail.com", "Тест smtp", body);
            try
            {
                Console.WriteLine("Sending email...");
                smtpClient.Send(message);
                Console.WriteLine("Email sent successfully.");
            }
            catch (SmtpException ex)
            {
                Console.WriteLine($"SMTP send failed: {ex.Message}");
                throw;
            }

            message.Dispose();

        }

        public void SendMessage()
        {
            MailMessage message = new MailMessage();
            message.From = new MailAddress(email); // Від кого
            message.To.Add("rasputinillya08@gmail.com"); // Кому
            message.Subject = "Тест smtp html"; // Тема
            message.Body = File.ReadAllText(@"C:\Users\cride\source\repos\NP\SFTP\BodyHtml.html");
            message.IsBodyHtml = true;

            try
            {
                Console.WriteLine("Sending email...");
                smtpClient.Send(message);
                Console.WriteLine("Email sent successfully.");
            }
            catch (SmtpException ex)
            {
                Console.WriteLine($"SMTP send failed: {ex.Message}");
                throw;
            }
        }



        public void SendHtmlMessage()
        {
            MailMessage message = new MailMessage();
            message.From = new MailAddress(email); // Від кого

            string to = "";
            message.To.Add(to);

            string html = File.ReadAllText(@"C:\itstep\3 семестр\SP411\NP\04_SMTP\04_SMTP\templates\mailMessage.html");
            html = html.Replace("$UserEmail", to);
        }
        
    }
}