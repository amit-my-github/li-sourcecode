using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Send sharing assigned notification email class
    /// </summary>
    public class SendSharingAssignedNotificationEmail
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
        /// Gets or sets the read access mailing list.
        /// </summary>
        /// <value>
        /// The read access mailing list.
        /// </value>
        public List<string> ReadAccessMailingList { get; set; }

        /// <summary>
        /// Gets or sets the write access mailing list.
        /// </summary>
        /// <value>
        /// The write access mailing list.
        /// </value>
        public List<string> WriteAccessMailingList { get; set; }
    }
}
