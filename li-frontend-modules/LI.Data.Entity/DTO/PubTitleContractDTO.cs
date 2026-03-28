using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Pub title contract dto class
    /// </summary>
    /// <seealso cref="PubTitleContract" />
    [Serializable]
    public class PubTitleContractDTO : PubTitleContract
    {
        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the publication title.
        /// </summary>
        /// <value>
        /// The publication title.
        /// </value>
        public string PublicationTitle { get; set; }
    }
}
