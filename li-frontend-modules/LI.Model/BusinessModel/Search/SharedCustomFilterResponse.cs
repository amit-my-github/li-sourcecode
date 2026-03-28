using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Shared custom filter response class
    /// </summary>
    public class SharedCustomFilterResponse
    {
        /// <summary>
        /// Gets or sets the name of the filter.
        /// </summary>
        /// <value>
        /// The name of the filter.
        /// </value>
        public string FilterName { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public int SharingType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send email].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send email]; otherwise, <c>false</c>.
        /// </value>
        public bool SendEmail { get; set; }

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
        /// Gets or sets the type of the company access.
        /// </summary>
        /// <value>
        /// The type of the company access.
        /// </value>
        public string CompanyAccessType { get; set; }
    }
}