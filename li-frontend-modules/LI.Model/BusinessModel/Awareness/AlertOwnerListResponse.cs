using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert owner list response class
    /// </summary>
    public class AlertOwnerListResponse
    {
        /// <summary>
        /// Gets or sets the alert owner response list.
        /// </summary>
        /// <value>
        /// The alert owner response list.
        /// </value>
        public List<AlertOwnerResponse> AlertOwners { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
    }
}
