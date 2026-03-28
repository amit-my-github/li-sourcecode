using System.Collections.Generic;

namespace LI.Model.BusinessModel.Publisher
{
    /// <summary>
    /// Publisher sso list item class
    /// </summary>
   public class PublisherSsoListItem
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the URL prefixes.
        /// </summary>
        /// <value>
        /// The URL prefixes.
        /// </value>
        public List<string> UrlPrefixes { get; set; }

        /// <summary>
        /// Gets or sets the protocol.
        /// </summary>
        /// <value>
        /// The protocol.
        /// </value>
        public string Protocol { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="PublisherSsoListItem"/> is status.
        /// </summary>
        /// <value>
        ///   <c>true</c> if status; otherwise, <c>false</c>.
        /// </value>
        public bool Status { get; set; }
    }
}
