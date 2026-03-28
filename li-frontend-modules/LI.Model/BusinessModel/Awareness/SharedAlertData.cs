using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Shared alert data class
    /// </summary>
    public class SharedAlertData
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SharedAlertData"/> class.
        /// </summary>
        public SharedAlertData()
        {
            SharedDepartmentAccessRight = new List<SharedDepartmentAccessRight>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the type of the alert.
        /// </summary>
        /// <value>
        /// The type of the alert.
        /// </value>
        public int AlertType { get; set; }

        /// <summary>
        /// Gets or sets the company access rights.
        /// </summary>
        /// <value>
        /// The company access rights.
        /// </value>
        public string CompanyAccessRights { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send notification.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is send notification; otherwise, <c>false</c>.
        /// </value>
        public bool IsSendNotification { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is no alert to owner.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is no alert to owner; otherwise, <c>false</c>.
        /// </value>
        public bool IsNoAlertToOwner { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the copy to.
        /// </summary>
        /// <value>
        /// The copy to.
        /// </value>
        public string CopyTo { get; set; }

        /// <summary>
        /// Gets or sets the shared department access right.
        /// </summary>
        /// <value>
        /// The shared department access right.
        /// </value>
        public ICollection<SharedDepartmentAccessRight> SharedDepartmentAccessRight { get; private set; }

        /// <summary>
        /// Gets or sets the last search date.
        /// </summary>
        /// <value>
        /// The last search date.
        /// </value>
        public DateTime? LastSearchDate { get; set; }

        /// <summary>
        /// Gets or sets the is subscribed for email.
        /// </summary>
        /// <value>
        /// The is subscribed for email.
        /// </value>
        public bool? IsSubscribedForEmail { get; set; }

        #endregion

    }
}
