using System.Collections.Generic;
using LI.Model.BusinessModel.Search;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Access code service proxy class.
    /// </summary>
    public class AccessCodeServiceProxy : ServiceProxyBase, IAccessCodeServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCodeServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public AccessCodeServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/AccessCode/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <returns>
        /// Return access code list.
        /// </returns>
        public ICollection<AccessCodes> GetAccessCodes()
        {
            return GetRequest<ICollection<AccessCodes>>("GetAccessCodes", null);
        }
        #endregion
    }
}
