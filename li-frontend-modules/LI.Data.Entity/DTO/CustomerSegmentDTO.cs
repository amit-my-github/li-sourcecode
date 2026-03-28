using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Customer segment dto class
    /// </summary>
    /// <seealso cref="CustomerSegment" />
    [Serializable]
    public class CustomerSegmentDTO : CustomerSegment
    {
        /// <summary>
        /// Gets or sets the name of the customer segment unit.
        /// </summary>
        /// <value>
        /// The name of the customer segment unit.
        /// </value>
        public string CustomerSegmentUnitName { get; set; }
    }
}
