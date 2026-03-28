using System.Collections.Generic;

namespace LI.Model.BusinessModel.Publisher
{
    /// <summary>
    /// Publisher contract response class
    /// </summary>
    public class PublisherContractResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherContractResponse"/> class.
        /// </summary>
        public PublisherContractResponse()
        {
            PublisherContractItems = new List<PublisherContractItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the publisher contract items.
        /// </summary>
        /// <value>
        /// The publisher contract items.
        /// </value>
        public ICollection<PublisherContractItem> PublisherContractItems { get; private set; }

        #endregion
    }
}
