using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Send sharing removed notification email class
    /// </summary>
    public class SendSharingRemovedNotificationEmail
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SendSharingRemovedNotificationEmail"/> class.
        /// </summary>
        public SendSharingRemovedNotificationEmail()
        {
            GlobalPlaceholders = new Dictionary<string, string>();
            TemplatePlaceholders = new Dictionary<string, string>();
            RemoveShareEmails = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the global placeholders.
        /// </summary>
        /// <value>
        /// The global placeholders.
        /// </value>
        public Dictionary<string, string> GlobalPlaceholders { get; private set; }

        /// <summary>
        /// Gets or sets the template placeholders.
        /// </summary>
        /// <value>
        /// The template placeholders.
        /// </value>
        public Dictionary<string, string> TemplatePlaceholders { get; private set; }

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
        public ICollection<string> RemoveShareEmails { get; private set; }

        #endregion
    }
}
