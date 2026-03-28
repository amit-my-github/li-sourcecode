using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Company access dto class
    /// </summary>
    /// <seealso cref="CompanyAccess" />
    [Serializable]
    public class CompanyAccessDTO : CompanyAccess
    {
        /// <summary>
        /// Gets or sets the name of the publication title.
        /// </summary>
        /// <value>
        /// The name of the publication title.
        /// </value>
        public string PublicationTitleName { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the display code.
        /// </summary>
        /// <value>
        /// The display code.
        /// </value>
        public string DisplayCode { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

    }
}
