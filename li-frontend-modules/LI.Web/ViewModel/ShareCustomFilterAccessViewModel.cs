using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Share custom filter access view model class
    /// </summary>
    public class ShareCustomFilterAccessViewModel
    {
        /// <summary>
        /// Gets or sets the custom filter identifier.
        /// </summary>
        /// <value>
        /// The custom filter identifier.
        /// </value>
        public int CustomFilterId { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        /// <summary>
        /// Gets or sets the name of the custom filter.
        /// </summary>
        /// <value>
        /// The name of the custom filter.
        /// </value>
        public string CustomFilterName { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public int SharingType { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is send notification email to user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is send notification email to user; otherwise, <c>false</c>.
        /// </value>
        public bool IsSendNotificationEmailToUser { get; set; }
        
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
        /// Gets or sets the type of the company access.
        /// </summary>
        /// <value>
        /// The type of the company access.
        /// </value>
        public string CompanyAccessType { get; set; }
    }
}