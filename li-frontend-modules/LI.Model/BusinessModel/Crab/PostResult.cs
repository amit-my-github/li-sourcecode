using System.Collections.Generic;

namespace LI.Model.BusinessModel.Crab
{
    /// <summary>
    /// Post result class
    /// </summary>
    public class PostResult
    {
        /// <summary>
        /// Gets or sets the delivery identifier.
        /// </summary>
        /// <value>
        /// The delivery identifier.
        /// </value>
        public long DeliveryId { get; set; }
        
        /// <summary>
        /// Gets or sets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public IDictionary<string, string> DocumentIds { get; set; }

        /// <summary>
        /// Gets or sets the errors.
        /// </summary>
        /// <value>
        /// The errors.
        /// </value>
        public IDictionary<string, string> Errors { get; set; }
        
    }
}
