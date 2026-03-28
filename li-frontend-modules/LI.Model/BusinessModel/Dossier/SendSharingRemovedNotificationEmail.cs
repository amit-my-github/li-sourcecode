using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Send sharing removed notification email class
    /// </summary>
    public class SendSharingRemovedNotificationEmail
    {
        /// <summary>
        /// Gets or sets the global placeholders.
        /// </summary>
        /// <value>
        /// The global placeholders.
        /// </value>
        public Dictionary<string, string> GlobalPlaceholders { get; set; }

        /// <summary>
        /// Gets or sets the template placeholders.
        /// </summary>
        /// <value>
        /// The template placeholders.
        /// </value>
        public Dictionary<string, string> TemplatePlaceholders { get; set; }

        /// <summary>
        /// Gets or sets the key of the template.
        /// </summary>
        /// <value>
        /// The name of the template.
        /// </value>
        public string TemplateKey { get; set; }

        /// <summary>
        /// Gets or sets the remove share emails.
        /// </summary>
        /// <value>
        /// The remove share emails.
        /// </value>
        public List<string> RemoveShareEmails { get; set; }
    }
}
