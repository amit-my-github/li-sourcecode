using LI.Core.Common.Constants;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace LI.Core.Mail
{
    /// <summary>
    /// Mail sender class
    /// </summary>
    public class MailSender : IMailSender
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="MailSender"/> class.
        /// </summary>
        public MailSender()
        {
            ToAddress = new MailAddressCollection();
            Cc = new MailAddressCollection();
            Bcc = new MailAddressCollection();
            ReplyToAddress = new MailAddressCollection();
            MailAttachment = new List<Attachment>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets from address.
        /// </summary>
        /// <value>
        /// From address.
        /// </value>
        public MailAddress FromAddress { get; set; }

        /// <summary>
        /// Gets or sets to address.
        /// </summary>
        /// <value>
        /// To address.
        /// </value>
        public MailAddressCollection ToAddress { get; }

        /// <summary>
        /// Gets or sets the carbon copy.
        /// </summary>
        /// <value>
        /// The carbon copy.
        /// </value>
        public MailAddressCollection Cc { get; }

        /// <summary>
        /// Gets or sets the blind carbon copy.
        /// </summary>
        /// <value>
        /// The blind carbon copy.
        /// </value>
        public MailAddressCollection Bcc { get; }

        /// <summary>
        /// Gets or sets the reply to address.
        /// </summary>
        /// <value>
        /// The reply to address.
        /// </value>
        public MailAddressCollection ReplyToAddress { get; }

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
        /// Gets or sets a value indicating whether this instance is HTML body.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is HTML body; otherwise, <c>false</c>.
        /// </value>
        public bool IsHtmlBody { get; set; }

        /// <summary>
        /// Gets or sets the mail attachment.
        /// </summary>
        /// <value>
        /// The mail attachment.
        /// </value>
        public ICollection<Attachment> MailAttachment { get; }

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

        #endregion

        #region Methods

        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            FromAddress = null;
            ToAddress.Clear();
            Cc.Clear();
            Bcc.Clear();
            ReplyToAddress.Clear();
            Subject = null;
            MessageBody = null;
            IsHtmlBody = true;
            MailAttachment.Clear();
            SmtpUserName = null;
            SmtpPassword = null;
        }

        /// <summary>
        /// Sends mail.
        /// </summary>
        /// <exception cref="Exception">The e-mail address of the sender not specified.</exception>
        [ExcludeFromCodeCoverage]
        public void Send()
        {
            using (var message = new MailMessage())
            {
                FillData(message);
                Send(message);
            }
        }

        /// <summary>
        /// Sends with the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        [ExcludeFromCodeCoverage]
        public void Send(MailMessage message)
        {
#pragma warning disable S5332 // EnableSsl should be set to true. EnableSsl is set from configuration.
            using (var client = new SmtpClient())
            {
                SetClientAndMessage(client, message);
                client.Send(message);
            }
#pragma warning restore S5332 // EnableSsl should be set to true.
        }

        /// <summary>
        /// Gets the name of the SMTP server.
        /// </summary>
        /// <returns>
        /// Return smtp server name.
        /// </returns>
        [ExcludeFromCodeCoverage]
        public string GetSmtpServerName()
        {
#pragma warning disable S5332 // EnableSsl should be set to true. EnableSsl is set from configuration.
            using (var client = new SmtpClient())
            {
                return client.Host;
            }
#pragma warning restore S5332 // EnableSsl should be set to true.
        }

        /// <summary>
        /// Fills the data.
        /// </summary>
        /// <param name="message">The message.</param>
        private void FillData(MailMessage message)
        {
            if (FromAddress != null)
            {
                message.From = FromAddress;
            }

            if (ToAddress != null && ToAddress.Count > 0)
            {
                foreach (var item in ToAddress)
                {
                    message.To.Add(item);
                }
            }

            if (Cc != null && Cc.Count > 0)
            {
                foreach (var cc in Cc)
                {
                    message.CC.Add(cc);
                }
            }

            if (Bcc != null && Bcc.Count > 0)
            {
                foreach (var item in Bcc)
                {
                    message.Bcc.Add(item);
                }
            }

            if (ReplyToAddress != null && ReplyToAddress.Count > 0)
            {
                foreach (var item in ReplyToAddress)
                {
                    message.ReplyToList.Add(item);
                }
            }

            message.Subject = Subject;
            message.Body = MessageBody;
            message.IsBodyHtml = IsHtmlBody;

            if (MailAttachment.Count > 0)
            {
                foreach (var item in MailAttachment)
                {
                    if (!string.IsNullOrWhiteSpace(item.Name))
                    {
                        item.Name = Text.IsoLatin1AccentFilter.RemoveAccents(item.Name);
                    }
                    item.NameEncoding = Encoding.UTF8;
                    message.Attachments.Add(item);
                }
            }
        }


        /// <summary>
        /// Sets the client and message.
        /// </summary>
        /// <param name="client">The client.</param>
        /// <param name="message">The message.</param>
        private void SetClientAndMessage(SmtpClient client, MailMessage message)
        {
            if (!string.IsNullOrWhiteSpace(SmtpUserName) && !string.IsNullOrWhiteSpace(SmtpPassword))
            {
                client.Credentials = new NetworkCredential(SmtpUserName, SmtpPassword);
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
            }
            if (!string.IsNullOrWhiteSpace(client.PickupDirectoryLocation) && client.DeliveryMethod == SmtpDeliveryMethod.SpecifiedPickupDirectory)
            {
                client.PickupDirectoryLocation = client.PickupDirectoryLocation.TrimEnd('\\') + @"\" + DateTime.Today.ToString(DateFormat.ApplicationDefaultShortDateReverse, CultureInfo.InvariantCulture);
                if (!Directory.Exists(client.PickupDirectoryLocation))
                {
                    Directory.CreateDirectory(client.PickupDirectoryLocation);
                }
                message.BodyEncoding = Encoding.UTF8;
            }
        }

        #endregion
    }
}