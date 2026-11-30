using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace _31241025045_LeDiemQuynh.Extension;

public class EmailServiceNew
{
    private readonly IConfiguration _config;

    public EmailServiceNew(IConfiguration config)
    {
        _config = config;
    }

    public void SendOrderConfirmationEmail(string toEmail, string subject, string body)
    {
        var smtpServer = _config["Email:SmtpServer"] ?? "smtp.gmail.com";
        var port = int.TryParse(_config["Email:Port"], out var p) ? p : 587;
        var senderEmail = _config["Email:SenderEmail"];
        var senderName = _config["Email:SenderName"] ?? "31241025045 - Lê Diễm Quỳnh";
        var appPassword = _config["Email:AppPassword"]?.Replace(" ", "");

        using var client = new SmtpClient(smtpServer, port)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(senderEmail, appPassword)
        };

        using var mailMessage = new MailMessage
        {
            From = new MailAddress(senderEmail, senderName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        mailMessage.To.Add(toEmail);

        client.Send(mailMessage);
    }
}