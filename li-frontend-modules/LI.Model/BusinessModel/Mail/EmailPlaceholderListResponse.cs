using System.Collections.Generic;
namespace LI.Model.BusinessModel.Mail
{
    /// <summary>
    /// Email Template list response class
    /// </summary>
   public class EmailPlaceholderListResponse
    {
        /// <summary>
        /// Gets or sets the list of email place holder record.
        /// </summary>
        /// <value>
        /// The email placeholder record.
        /// </value>
        public List<EmailPlaceholder> EmailPlaceholders{ get; set; }

        /// <summary>
        /// Gets or sets the fix email placeholder count.
        /// </summary>
        /// <value>
        /// The fix email placeholder count.
        /// </value>
        public int GetFixedEmailPlaceholderCount { get; set; }
    }
}
