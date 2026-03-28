using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Publisher and publication request class.
    /// </summary>
    public class PublisherAndPublicationRequest
    {
        /// <summary>
        /// Gets or sets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public List<int> CompanyIds { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the publication title.
        /// </summary>
        /// <value>
        /// The publication title.
        /// </value>
        public string PublicationTitle { get; set; }

        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int LoggedInUserId { get; set; }

    }
}
