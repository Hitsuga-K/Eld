using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Module5App
{
    // Отправка письма и файла с результатом фильма.
    public class MailService
    {
        public void SendMovieResult(string server, int port, string user, string password, bool useSsl,
            string recipient, string subject, string body, string movieResult)
        {
            string fileName = Path.Combine(Path.GetTempPath(), "movie_search_result.txt");
            File.WriteAllText(fileName, movieResult, Encoding.UTF8);

            try
            {
                using (MailMessage message = new MailMessage())
                {
                    message.From = new MailAddress(user);
                    message.To.Add(recipient);
                    message.Subject = subject;
                    message.Body = body;
                    message.Attachments.Add(new Attachment(fileName));

                    using (SmtpClient client = new SmtpClient(server, port))
                    {
                        client.EnableSsl = useSsl;
                        client.Credentials = new NetworkCredential(user, password);
                        client.Send(message);
                    }
                }
            }
            finally
            {
                try { File.Delete(fileName); } catch { }
            }
        }
    }
}
