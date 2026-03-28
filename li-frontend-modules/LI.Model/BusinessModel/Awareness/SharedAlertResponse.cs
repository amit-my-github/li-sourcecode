using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Shared alert response class
    /// </summary>
    public class SharedAlertResponse
    {

        /// <summary>
        /// Gets or sets the name of the aler.
        /// </summary>
        /// <value>
        /// The name of the aler.
        /// </value>
        public string AlertName { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public int SharingType { get; set; }

        /// <summary>
        /// Gets or sets the type of the complany access.
        /// </summary>
        /// <value>
        /// The type of the complany access.
        /// </value>
        public string CompanyAccessType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send notification email to user].
        /// </summary>
        /// <value>
        /// <c>true</c> if [send notification email to user]; otherwise, <c>false</c>.
        /// </value>
        public bool SendNotificationEmailToUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send alert email].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send alert email]; otherwise, <c>false</c>.
        /// </value>
        public bool SendAlertEmail { get; set; }

        /// <summary>
        /// Gets or sets the sharing data.
        /// </summary>
        /// <value>
        /// The sharing data.
        /// </value>
        public List<User.UserSharingData> SharingList { get; set; }

        /// <summary>
        /// Gets or sets the remark.
        /// </summary>
        /// <value>
        /// The remark.
        /// </value>
        public string Remark { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is no alerts to owner.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is no alerts to owner; otherwise, <c>false</c>.
        /// </value>
        public bool IsNoAlertsToOwner { get; set; }

        /// <summary>
        /// Gets or sets the copy top item.
        /// </summary>
        /// <value>
        /// The copy top item.
        /// </value>
        public List<string> CopyToItem { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is university.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is university; otherwise, <c>false</c>.
        /// </value>
        public bool IsUniversity { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is government company.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is government company; otherwise, <c>false</c>.
        /// </value>
        public bool IsGovernmentCompany { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is library alert.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is library alert; otherwise, <c>false</c>.
        /// </value>
        public bool IsLibraryAlert { get; set; }
    }
}