using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Custom filter change owner request
    /// </summary>
    public class CustomFilterChangeOwnerRequest
    {
        /// <summary>
        /// Gets or sets the owners.
        /// </summary>
        /// <value>
        /// The owners.
        /// </value>
        public ICollection<CustomFilterOwner> Owners { get; set; }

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
    }
}