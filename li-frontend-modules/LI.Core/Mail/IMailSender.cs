using System.Collections.Generic;
using System.Net.Mail;

namespace LI.Core.Mail
{
    /// <summary>
    /// Interface for the i mail sender.
    /// </summary>
    public interface IMailSender
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets from address.
        /// </summary>
        /// <value>
        /// From address.
        /// </value>
        MailAddress FromAddress { get; set; }

        /// <summary>
        /// Gets or sets to address.
        /// </summary>
        /// <value>
        /// To address.
        /// </value>
        MailAddressCollection ToAddress { get; }

        /// <summary>
        /// Gets or sets the carbon copy.
        /// </summary>
        /// <value>
        /// The carbon copy.
        /// </value>
        MailAddressCollection Cc { get; }

        /// <summary>
        /// Gets or sets the blind carbon copy.
        /// </summary>
        /// <value>
        /// The blind carbon copy.
        /// </value>
        MailAddressCollection Bcc { get; }

        /// <summary>
        /// Gets or sets the reply to address.
        /// </summary>
        /// <value>
        /// The reply to address.
        /// </value>
        MailAddressCollection ReplyToAddress { get; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        string Subject { get; set; }

        /// <summary>
        /// Gets or sets the message body.
        /// </summary>
        /// <value>
        /// The message body.
        /// </value>
        string MessageBody { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is HTML body.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is HTML body; otherwise, <c>false</c>.
        /// </value>
        bool IsHtmlBody { get; set; }

        /// <summary>
        /// Gets or sets the mail attachment.
        /// </summary>
        /// <value>
        /// The mail attachment.
        /// </value>
        ICollection<Attachment> MailAttachment { get; }

        /// <summary>
        /// Gets or sets the name of the SMTP user.
        /// </summary>
        /// <value>
        /// The name of the SMTP user.
        /// </value>
        string SmtpUserName { get; set; }

        /// <summary>
        /// Gets or sets the SMTP password.
        /// </summary>
        /// <value>
        /// The SMTP password.
        /// </value>
        string SmtpPassword { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Resets this instance.
        /// </summary>
        void Reset();

        /// <summary>
        /// Sends mail.
        /// </summary>
        void Send();

        /// <summary>
        /// Sends with the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        void Send(MailMessage message);

        /// <summary>
        /// Gets the name of the SMTP server.
        /// </summary>
        /// <returns>Return smtp server name.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        string GetSmtpServerName();

        #endregion
    }
}