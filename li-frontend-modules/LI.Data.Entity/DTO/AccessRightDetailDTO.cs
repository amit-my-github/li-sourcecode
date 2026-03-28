using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Access right detail dto class
    /// </summary>
    /// <seealso cref="AccessRightsDetail" />
    [Serializable]
    public class AccessRightDetailDTO : AccessRightsDetail
    {
        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }
    }
}
