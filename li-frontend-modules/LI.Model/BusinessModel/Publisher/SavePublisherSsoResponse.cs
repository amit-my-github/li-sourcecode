using System.Collections.Generic;

namespace LI.Model.BusinessModel.Publisher
{
    /// <summary>
    /// Save publisher sso response class
    /// </summary>
    public class SavePublisherSsoResponse
    {
        /// <summary>
        /// Gets or sets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<string> Companies { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

    }
}
