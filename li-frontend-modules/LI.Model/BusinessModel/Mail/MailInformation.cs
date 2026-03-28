using System.Net.Mail;

namespace LI.Model.BusinessModel.Mail
{
    /// <summary>
    /// Mail information class
    /// </summary>
    public class MailInformation
    {
        /// <summary>
        /// Gets or sets from mail address.
        /// </summary>
        /// <value>
        /// From address.
        /// </value>
        public MailAddress From { get; set; }

        /// <summary>
        /// Gets or sets to mail address.
        /// </summary>
        /// <value>
        /// To address.
        /// </value>
        public MailAddressCollection To { get; set; }

        /// <summary>
        /// Gets or sets the carbon copy address.
        /// </summary>
        /// <value>
        /// The carbon copy.
        /// </value>
        public MailAddressCollection Cc { get; set; }

        /// <summary>
        /// Gets or sets the blind carbon copy address.
        /// </summary>
        /// <value>
        /// The blind carbon copy address.
        /// </value>
        public MailAddressCollection Bcc { get; set; }

        /// <summary>
        /// Gets or sets the reply to.
        /// </summary>
        /// <value>
        /// The reply to.
        /// </value>
        public MailAddressCollection ReplyTo { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the message body.
        /// </summary>
        /// <value>
        /// The message body.
        /// </value>
        public string MessageBody { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance include HTML body.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance include HTML body; otherwise, <c>false</c>.
        /// </value>
        public bool IsHtmlBody { get; set; }

        /// <summary>
        /// Gets or sets the mail attachment.
        /// </summary>
        /// <value>
        /// The mail attachment.
        /// </value>
        public Attachment MailAttachment { get; set; }

        /// <summary>
        /// Gets or sets the name of the SMTP user.
        /// </summary>
        /// <value>
        /// The name of the SMTP user.
        /// </value>
        public string SmtpUserName { get; set; }

        /// <summary>
        /// Gets or sets the SMTP password.
        /// </summary>
        /// <value>
        /// The SMTP password.
        /// </value>
        public string SmtpPassword { get; set; }
    }
}