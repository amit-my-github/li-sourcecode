using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Library
{
    /// <summary>
    /// Library Book Collection Service Proxy Class
    /// </summary>
    public class LibraryBookCollectionServiceProxy : ServiceProxyBase, ILibraryBookCollectionServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogServiceProxy" /> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public LibraryBookCollectionServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Library/LibraryBookCollection/";
            SubSiteCode = siteCode;

        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the library book collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library book collection access details for specified company.
        /// </returns>
        public ICollection<LibraryBookCollectionAccessDetail> GetLibraryBookCollectionAccess(int companyId, string publisher)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"publisher", publisher}
            };
            return GetRequest<ICollection<LibraryBookCollectionAccessDetail>>("GetLibraryBookCollectionAccess", queryParam);
        }

        /// <summary>
        /// Saves the library book collection access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SaveLibraryBookCollectionAccess(LibraryBookCollectionAccessSaveRequest request)
        {
            return MakeRequest<string, LibraryBookCollectionAccessSaveRequest>("SaveLibraryBookCollectionAccess", ServiceRequestType.Post, request);
        }


        #endregion
    }
}
