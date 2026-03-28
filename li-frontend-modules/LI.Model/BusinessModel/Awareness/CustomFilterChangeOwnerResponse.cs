using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Custom filter change owner response class
    /// </summary>
    public class CustomFilterChangeOwnerResponse
    {
        /// <summary>
        /// Gets or sets the custom filter owner details.
        /// </summary>
        /// <value>
        /// The custom filter owner details.
        /// </value>
        public ICollection<CustomFilterOwnerDetail> CustomFilterOwnerDetails { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; } 
    }
}