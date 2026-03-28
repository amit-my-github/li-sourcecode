using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Add awareness to homepage response class
    /// </summary>
    public class AddAwarenessToHomepageResponse
    {
        /// <summary>
        /// Gets or sets the add to homepage awareness list response.
        /// </summary>
        /// <value>
        /// The add to homepage awareness list response.
        /// </value>
        public ICollection<AddToHomepageAwarenessListResponse> AddToHomepageAwarenessListResponse { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
    }
}
