using System.Collections.Generic;
using System.Net.Mail;

namespace LI.Model.BusinessModel.Mail
{
    /// <summary>
    /// Mail manager data class
    /// </summary>
    public class MailData
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MailData"/> class.
        /// </summary>
        public MailData()
        {
            MailAttachment = new List<Attachment>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets from name.
        /// </summary>
        /// <value>
        /// From name.
        /// </value>
        public string FromName { get; set; }

        /// <summary>
        /// Gets or sets from email.
        /// </summary>
        /// <value>
        /// From email.
        /// </value>
        public string FromEmail { get; set; }

        /// <summary>
        /// Gets or sets to email.
        /// </summary>
        /// <value>
        /// To email.
        /// </value>
        public string ToEmail { get; set; }

        /// <summary>
        /// Gets or sets the name of the reply to.
        /// </summary>
        /// <value>
        /// The name of the reply to.
        /// </value>
        public string ReplyToName { get; set; }

        /// <summary>
        /// Gets or sets the reply to email.
        /// </summary>
        /// <value>
        /// The reply to email.
        /// </value>
        public string ReplyToEmail { get; set; }

        /// <summary>
        /// Gets or sets the carbon copy.
        /// </summary>
        /// <value>
        /// The carbon copy.
        /// </value>
        public string Cc { get; set; }

        /// <summary>
        /// Gets or sets the blind carbon copy.
        /// </summary>
        /// <value>
        /// The blind carbon copy.
        /// </value>
        public string Bcc { get; set; }

        /// <summary>
        /// Gets or sets the is HTML body.
        /// </summary>
        /// <value>
        /// The is HTML body.
        /// </value>
        public bool IsHtmlBody { get; set; }

        /// <summary>
        /// Gets or sets the mail attachment.
        /// </summary>
        /// <value>
        /// The mail attachment.
        /// </value>
        public ICollection<Attachment> MailAttachment { get; private set; }

        #endregion
    }
}