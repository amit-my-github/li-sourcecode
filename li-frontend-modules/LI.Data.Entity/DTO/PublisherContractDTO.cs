using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Publisher contract dto class
    /// </summary>
    /// <seealso cref="PublisherContract" />
    [Serializable]
    public class PublisherContractDTO : PublisherContract
    {
        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }
    }
}
