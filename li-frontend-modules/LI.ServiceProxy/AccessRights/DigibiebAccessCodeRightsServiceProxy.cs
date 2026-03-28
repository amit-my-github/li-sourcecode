using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.AccessRights
{

    /// <summary>
    /// Digibieb access code rights service proxy class
    /// </summary>
    public class DigibiebAccessCodeRightsServiceProxy : ServiceProxyBase, IDigibiebAccessCodeRightsServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AccessRightsServiceProxy class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public DigibiebAccessCodeRightsServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/AccessRights/DigibiebAccessCodeRights/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods


        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns>
        /// Returns all publishers
        /// </returns>
        public ICollection<AccessRightPublisher> GetPublishers(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<AccessRightPublisher>>("GetPublishers", queryParam);
        }

        /// <summary>
        /// Gets the digibieb access codes by publisher.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code binding information of publisher based on publisher name
        /// </returns>
        public ICollection<AccessCode> GetDigibiebAccessCodesByPublisher(string name, int companyId, string searchText)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"name", name},
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"searchText", searchText}
            };
            return GetRequest<ICollection<AccessCode>>("GetDigibiebAccessCodesByPublisher", queryParam);
        }

        /// <summary>
        /// Saves the digibieb access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string SaveDigibiebAccessCodes(SaveCompanyAccessRightRequest requestData)
        {
            return MakeRequest<string, SaveCompanyAccessRightRequest>("SaveDigibiebAccessCodes", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Imports the access.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return status with Non-license and non-Isbn data
        /// </returns>
        public ImportDigibiebAccessResponse ImportAccess(ImportDigibiebAccessRequest requestData)
        {
            return MakeRequest<ImportDigibiebAccessResponse, ImportDigibiebAccessRequest>("ImportAccess", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Saves the library book collection access.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SaveLibraryBookCollectionAccess(LibraryBookCollectionAccessSaveRequest requestData)
        {
            return MakeRequest<string, LibraryBookCollectionAccessSaveRequest>("SaveLibraryBookCollectionAccess", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the publisher by ISBN.
        /// </summary>
        /// <param name="isbnNumber"></param>
        /// <returns>
        /// Returns publisher name
        /// </returns>
        public string GetPublisherByIsbn(string isbnNumber)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"isbnNumber", isbnNumber}
            };
            return GetRequest<string>("GetPublisherByIsbn", queryParam);
        }

        #endregion
    }
}