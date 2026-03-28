using System.Collections.Generic;
namespace LI.Model.BusinessModel.Mail
{
    /// <summary>
    /// The email template list response class.
    /// </summary>
    public class EmailTemplateListResponse
    {
        /// <summary>
        /// Gets or sets the email templates.
        /// </summary>
        /// <value>
        /// The email templates.
        /// </value>
        public List<EmailTemplate> EmailTemplates { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }
    }
}
