using System.Collections.Generic;
using LI.Model.BusinessModel.Mail;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Interface for the mail manager.
    /// </summary>
    public interface IMailManager : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the template placeholders.
        /// </summary>
        /// <value>
        /// The template placeholders.
        /// </value>
        Dictionary<string, string> TemplatePlaceholders { get; set; }

        /// <summary>
        /// Gets or sets the global placeholders.
        /// </summary>
        /// <value>
        /// The global placeholders.
        /// </value>
        Dictionary<string, string> GlobalPlaceholders { get; set; }

        /// <summary>
        /// Gets or sets the template text.
        /// </summary>
        /// <value>
        /// The template text.
        /// </value>
        string TemplateText { get; set; }

        /// <summary>
        /// Gets or sets the template key.
        /// </summary>
        /// <value>
        /// The template key.
        /// </value>
        string TemplateKey { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        string Subject { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Sets the template.
        /// </summary>
        void SetTemplate();

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns>
        /// Returns true if mail send sucessfully otherwise false
        /// </returns>
        bool SendMail(MailData data);

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="failedRecipients">The failed recipients.</param>
        /// <returns>
        /// Returns true if mail send sucessfully otherwise false
        /// </returns>
        bool SendMail(MailData data, List<string> failedRecipients);

        #endregion
    }
}