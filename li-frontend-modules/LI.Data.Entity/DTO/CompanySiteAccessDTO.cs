using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Company site access dto class
    /// </summary>
    /// <seealso cref="CompanySiteAccess" />
    [Serializable]
    public class CompanySiteAccessDTO : CompanySiteAccess
    {
        /// <summary>
        /// Gets or sets the name of the site.
        /// </summary>
        /// <value>
        /// The name of the site.
        /// </value>
        public string SiteName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is default.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is default; otherwise, <c>false</c>.
        /// </value>
        public bool IsDefault { get; set; }

        /// <summary>
        /// Gets or sets the site code.
        /// </summary>
        /// <value>
        /// The site code.
        /// </value>
        public string SiteCode { get; set; }

    }
}
