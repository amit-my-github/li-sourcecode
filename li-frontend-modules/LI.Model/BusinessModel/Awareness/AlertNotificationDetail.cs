using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert notification class.
    /// </summary>
    public class AlertNotificationDetail
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertNotificationDetail"/> class.
        /// </summary>
        public AlertNotificationDetail()
        {
            SharedUsers = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the alert.
        /// </summary>
        /// <value>
        /// The name of the alert.
        /// </value>
        public string AlertName { get; set; }

        /// <summary>
        /// Gets or sets the name of the owner.
        /// </summary>
        /// <value>
        /// The name of the owner.
        /// </value>
        public string OwnerName { get; set; }

        /// <summary>
        /// Gets or sets the owner email.
        /// </summary>
        /// <value>
        /// The owner email.
        /// </value>
        public string OwnerEmail { get; set; }

        /// <summary>
        /// Gets or sets the shared users.
        /// </summary>
        /// <value>
        /// The shared users.
        /// </value>
        public ICollection<string> SharedUsers { get; private set; }

        #endregion
    }
}
