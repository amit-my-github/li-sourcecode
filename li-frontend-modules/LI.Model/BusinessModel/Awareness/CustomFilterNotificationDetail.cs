using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Custom filter notification detail class.
    /// </summary>
    public class CustomFilterNotificationDetail
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterNotificationDetail"/> class.
        /// </summary>
        public CustomFilterNotificationDetail()
        {
            SharedUsers = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the custom filter.
        /// </summary>
        /// <value>
        /// The name of the custom filter.
        /// </value>
        public string CustomFilterName { get; set; }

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
