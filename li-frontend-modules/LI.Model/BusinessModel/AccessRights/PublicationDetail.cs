using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Publication detail class
    /// </summary>
    public class PublicationDetail
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PublicationDetail"/> class.
        /// </summary>
        public PublicationDetail()
        {
            AccessCode = new List<string>();
        }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the primary title.
        /// </summary>
        /// <value>
        /// The primary title.
        /// </value>
        public string PrimaryTitle { get; set; }

        /// <summary>
        /// Gets or sets the access code.
        /// </summary>
        /// <value>
        /// The access code.
        /// </value>
        public ICollection<string> AccessCode { get; private set; }
    }
}
