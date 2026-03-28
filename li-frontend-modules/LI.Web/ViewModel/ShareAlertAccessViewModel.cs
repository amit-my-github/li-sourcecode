using LI.Web.Core.Annotations;
using System.Collections.Generic;
using MaximumLengthValue = LI.Core.Database.Tables.Alert;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Share alert access view model class
    /// </summary>
    public class ShareAlertAccessViewModel
    {
        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets the name of the alert.
        /// </summary>
        /// <value>
        /// The name of the alert.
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
        /// Gets or sets the type of the company access.
        /// </summary>
        /// <value>
        /// The type of the company access.
        /// </value>
        public string CompanyAccessType { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is send notification email to user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is send notification email to user; otherwise, <c>false</c>.
        /// </value>
        public bool IsSendNotificationEmailToUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is no alerts to owner.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is no alerts to owner; otherwise, <c>false</c>.
        /// </value>
        public bool IsNoAlertsToOwner { get; set; }

        /// <summary>
        /// Gets or sets the copy to.
        /// </summary>
        /// <value>
        /// The copy to.
        /// </value>
        [MaximumLength(MaximumLengthValue.CopyTo)]
        [InputValidation]
        public string CopyTo { get; set; }
        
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
        /// Gets or sets the sharing list.
        /// </summary>
        /// <value>
        /// The sharing list.
        /// </value>
        public List<UserSharingDataViewModel> SharingList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send alert email].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send alert email]; otherwise, <c>false</c>.
        /// </value>
        public bool SendAlertEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is library alert.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is library alert; otherwise, <c>false</c>.
        /// </value>
        public bool IsLibraryAlert { get; set; }
    }
}