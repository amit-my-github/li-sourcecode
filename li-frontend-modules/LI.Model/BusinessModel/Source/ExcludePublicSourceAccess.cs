using System.Collections.Generic;

namespace LI.Model.BusinessModel.Source
{
    /// <summary>
    /// Exclude public source access class.
    /// </summary>
    public class ExcludePublicSourceAccess
    {
        /// <summary>
        /// Gets or sets the publisher identifier.
        /// </summary>
        /// <value>
        /// The publisher identifier.
        /// </value>
        public int PublisherId { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the exclude public source access details.
        /// </summary>
        /// <value>
        /// The exclude public source access details.
        /// </value>
        public ICollection<ExcludePublicSourceAccessDetail> ExcludePublicSourceAccessDetails { get; set; }
    }
}
