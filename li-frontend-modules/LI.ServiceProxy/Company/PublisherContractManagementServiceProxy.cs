using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Publisher contract management service proxy class
    /// </summary>
    /// <seealso cref="IPublisherContractManagementServiceProxy" />
    public class PublisherContractManagementServiceProxy : ServiceProxyBase, IPublisherContractManagementServiceProxy
    {

        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherContractManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public PublisherContractManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Company/PublisherContractManagement";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the contract.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns publisher contract list
        /// </returns>
        public ICollection<PublisherContract> GetContract(int id, int subSiteId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)},
                    {"subSiteId", subSiteId.ToString(CultureInfo.InvariantCulture)},
                };
            return GetRequest<List<PublisherContract>>("GetContract", queryParam);
        }
        
        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns response status</returns>
        public string Save(SavePublisherContractRequest requestData)
        {
            return MakeRequest<string, SavePublisherContractRequest>("Save", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of excel file
        /// </returns>
        public byte[] Export(PublisherContractReportRequest reportRequest)
        {
            return MakeRequest<byte[], PublisherContractReportRequest>("Export", ServiceRequestType.Post, reportRequest);
        }

        #endregion

    }
}