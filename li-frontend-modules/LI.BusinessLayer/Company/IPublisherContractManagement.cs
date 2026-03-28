using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the publisher contract management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IPublisherContractManagement : IBusinessBase
    {
        /// <summary>
        /// Saves the specified save request.
        /// </summary>
        /// <param name="requestData">The save request.</param>
        string Save(SavePublisherContractRequest requestData);

        /// <summary>
        /// Processes all in contract type.
        /// </summary>
        /// <param name="saveRequest">The save request.</param>
        /// <param name="doLogging">if set to true do logging.</param>
        /// <returns>
        /// Returns affected access code.
        /// </returns>
        ICollection<int> ProcessAllInContractType(SavePublisherContractRequest saveRequest, bool doLogging);

        /// <summary>
        /// Removes the contract expire access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns affected access rights
        /// </returns>
        DataSet RemoveContractExpireAccessCodes(int? companyId);
    }
}