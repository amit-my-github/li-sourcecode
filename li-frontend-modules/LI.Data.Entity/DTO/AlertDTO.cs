using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Alert dto class
    /// </summary>
    /// <seealso cref="Alert" />
    [Serializable]
    public class AlertDTO : Alert
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
    }
}
