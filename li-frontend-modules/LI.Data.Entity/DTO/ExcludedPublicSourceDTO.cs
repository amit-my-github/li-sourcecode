using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Excluded public source dto class
    /// </summary>
    /// <seealso cref="ExcludedPublicSource" />
    [Serializable]
    public class ExcludedPublicSourceDTO : ExcludedPublicSource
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
    }
}
