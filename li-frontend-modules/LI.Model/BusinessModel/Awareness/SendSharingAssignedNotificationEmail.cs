using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Send sharing assigned notification email class
    /// </summary>
    public class SendSharingAssignedNotificationEmail
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SendSharingAssignedNotificationEmail"/> class.
        /// </summary>
        public SendSharingAssignedNotificationEmail()
        {
            GlobalPlaceholders = new Dictionary<string, string>();
            TemplatePlaceholders = new Dictionary<string, string>();
            ReadAccessMailingList = new List<string>();
            WriteAccessMailingList = new List<string>();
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
        /// Gets or sets the read access mailing list.
        /// </summary>
        /// <value>
        /// The read access mailing list.
        /// </value>
        public ICollection<string> ReadAccessMailingList { get; private set; }

        /// <summary>
        /// Gets or sets the write access mailing list.
        /// </summary>
        /// <value>
        /// The write access mailing list.
        /// </value>
        public ICollection<string> WriteAccessMailingList { get; private set; }

        #endregion
    }
}
