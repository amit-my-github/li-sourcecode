using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Publication title dto class
    /// </summary>
    /// <seealso cref="PublicationTitle" />
    [Serializable]
    public class PublicationTitleDTO : PublicationTitle
    {
        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }
        
        /// <summary>
        /// Gets or sets the access code.
        /// </summary>
        /// <value>
        /// The access code.
        /// </value>
        public string AccessCode { get; set; }

        /// <summary>
        /// Gets or sets the external code.
        /// </summary>
        /// <value>
        /// The external code.
        /// </value>
        public string ExternalCode { get; set; }
    }
}
