using System.Net;
using System.Net.Mail;

namespace Shared.IdentityDtos
{
    public static class EmaillSettings
    {
        public static void SendEmail(EmailMessage email)
        {
            var client = new SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential("contact.elbana@gmail.com", "hgesswssyvchjbsw");
            client.Send("contact.elbana@gmail.com", email.To, email.Subject, email.Body);


        }
    }
}
