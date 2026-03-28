using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Access codes dto class
    /// </summary>
    /// <seealso cref="AccessCode" />
    [Serializable]
    public class AccessCodesDTO : AccessCode
    {
        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the site identifier.
        /// </summary>
        /// <value>
        /// The site id.
        /// </value>
        public int SiteId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is exclude.
        /// </summary>
        /// <value>
        ///  true instance indicate that whether access code is exclude for a particular user or not.
        /// </value>
        public bool IsExclude { get; set; }
    }
}
