using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Digibieb;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Digibieb
{
    /// <summary>
    /// Library book management service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="ILibraryBookManagementServiceProxy" />
    public class LibraryBookManagementServiceProxy : ServiceProxyBase, ILibraryBookManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public LibraryBookManagementServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/Digibieb/LibraryBookManagement/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns law areas.
        /// </returns>
        public LibraryBookUploadEssentialData GetLibraryBookUploadEssentialData(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<LibraryBookUploadEssentialData>("GetLibraryBookUploadEssentialData", queryParam);
        }

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        public long Save(LibraryBookUploadRequest request)
        {
            return MakeRequest<long, LibraryBookUploadRequest>("Save", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the knowhow customer integration.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Knowhow customer integration data
        /// </returns>
        public KnowhowCustomerIntegrationData GetKnowhowCustomerIntegration(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<KnowhowCustomerIntegrationData>("GetKnowhowCustomerIntegration", queryParam);
        }

        /// <summary>
        /// Updates the book upload status.
        /// </summary>
        /// <param name="libraryBookId">The library book identifier.</param>
        public void UpdateBookUploadStatus(long libraryBookId)
        {
            MakeRequest<object, long>("UpdateBookUploadStatus", ServiceRequestType.Post, libraryBookId);
        }
        
        /// <summary>
        /// Gets the name of the publisher.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return publisher name.</returns>
        public string GetPublisherName(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetPublisherName", queryParam);
        }

        /// <summary>
        /// Updates the library book price.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        public string UpdateLibraryBookPrice(LibraryBookPriceRequest requestData)
        {
            return MakeRequest<string, LibraryBookPriceRequest>("UpdateLibraryBookPrice", ServiceRequestType.Post, requestData);
        }

        #endregion

    }
}
