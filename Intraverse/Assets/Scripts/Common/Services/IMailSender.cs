using System.Collections.Generic;

namespace Intraverse.Common.Services
{
    public interface IMailSender
    {
        System.Threading.Tasks.Task SendMailAsync(MailContent mailContent);
    }

    public readonly struct MailContent
    {
        public readonly string subject;

        public readonly string body;

        public readonly IEnumerable<string> emails;

        public readonly IEnumerable<string> userLogins;

        public readonly IEnumerable<(byte[] file, string name)> files;

        public readonly string fromUserLogin;

        public MailContent(string subject, string body,
            IEnumerable<string> emails = null,
            IEnumerable<string> userLogins = null,
            string fromUserLogin = null,
            IEnumerable<(byte[] file, string name)> files = null)
        {
            this.subject = subject;
            this.body = body;
            this.emails = emails;
            this.userLogins = userLogins;
            this.fromUserLogin = fromUserLogin;
            this.files = files;
        }
    }
}