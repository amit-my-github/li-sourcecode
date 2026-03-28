using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Get custom filter fields request class
    /// </summary>
    public class GetCustomFilterFieldsRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the custom filter ids.
        /// </summary>
        /// <value>
        /// The custom filter ids.
        /// </value>
        public ICollection<int> CustomFilterIds { get; set; }
    }
}