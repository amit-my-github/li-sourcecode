using System.Collections.Generic;

namespace LI.Model.BusinessModel.Publisher
{
    /// <summary>
    /// Publisher sso list response class
    /// </summary>
    public class PublisherSsoListResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoListResponse"/> class.
        /// </summary>
        public PublisherSsoListResponse()
        {
            PublisherSsoList = new List<PublisherSsoListItem>();
        }

        #endregion

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the publisher sso list.
        /// </summary>
        /// <value>
        /// The publisher sso list.
        /// </value>
        public ICollection<PublisherSsoListItem> PublisherSsoList { get; private set; }
    }
}
