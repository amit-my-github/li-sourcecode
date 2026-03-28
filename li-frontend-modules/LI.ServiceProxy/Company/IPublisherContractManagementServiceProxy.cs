using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Interface for the publisher contract management service proxy.
    /// </summary>
    public interface IPublisherContractManagementServiceProxy : IServiceProxyBase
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

        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns response status</returns>
        string Save(SavePublisherContractRequest requestData);

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>Byte array of excel file</returns>
        byte[] Export(PublisherContractReportRequest reportRequest);
    }
}