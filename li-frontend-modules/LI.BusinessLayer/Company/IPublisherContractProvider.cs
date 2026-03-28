using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the  publisher contract provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IPublisherContractProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the contract.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns publisher contract list
        /// </returns>
        ICollection<PublisherContract> GetContract(int id, int subSiteId);
    }
}