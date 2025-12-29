using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;


namespace ExteraECommerceV2.Utilites
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // 0 references
            
      
            var client = new SmtpClient(host: "smtp.gmail.com", port: 587)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(userName: "mmm.zzz155mody@gmail.com", password: "vpbp yffr uncb kfde")
            };

            return client.SendMailAsync(
                message: new MailMessage(from: "your.email@live.com",
                to: email,
                subject,
                htmlMessage
            )
                { 
                    IsBodyHtml=true
                });
      

    }
}
}
