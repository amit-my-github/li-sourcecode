using System;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Fallback cache item class
    /// </summary>
    public class FallbackCacheItem
    {
        #region Properties

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }
        
        /// <summary>
        /// Gets or sets the type of the presentation.
        /// </summary>
        /// <value>
        /// The type of the presentation.
        /// </value>
        public string PresentationType { get; set; }

        /// <summary>
        /// Gets or sets the activation date.
        /// </summary>
        /// <value>
        /// The activation date.
        /// </value>
        public DateTime? ActivationDate { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        #endregion
    }
}
