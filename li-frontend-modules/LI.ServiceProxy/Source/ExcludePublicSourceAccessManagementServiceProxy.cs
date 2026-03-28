using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Source;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Exclude public source management service proxy class
    /// </summary>
    public class ExcludePublicSourceAccessManagementServiceProxy : ServiceProxyBase, IExcludePublicSourceAccessManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExcludePublicSourceAccessManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public ExcludePublicSourceAccessManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Source/ExcludePublicSourceAccessManagement";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the exclude public sources accesses.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>
        /// Returns excluded public source accesses.
        /// </returns>
        public ICollection<ExcludePublicSourceAccess> GetExcludePublicSourcesAccesses(int companyId, int subSiteId, int? profileId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"subSiteId", subSiteId.ToString(CultureInfo.InvariantCulture)},
                    {"profileId", profileId.HasValue ? profileId.Value.ToString(CultureInfo.InvariantCulture) : null}
                };
            return GetRequest<List<ExcludePublicSourceAccess>>("GetExcludePublicSourcesAccesses", queryParam);
        }

        /// <summary>
        /// Gets the sub site access by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns subsite access list by companyid</returns>
        public ICollection<SubSiteInformation> GetSubSiteAccessByCompanyId(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<List<SubSiteInformation>>("GetSubSiteAccessByCompanyId", queryParam);
        }

        /// <summary>
        /// Gets the access rights profile for public sources.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns access rights profile for public sources.
        /// </returns>
        public ICollection<AccessRightProfile> GetAccessRightsProfileForPublicSources(int subSiteId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"subSiteId", subSiteId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<AccessRightProfile>>("GetAccessRightsProfileForPublicSources", queryParam);
        }

        /// <summary>
        /// Saves the specified exclude public source access request.
        /// </summary>
        /// <param name="excludePublicSourceAccessRequest">The exclude public source access request.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string Save(ExcludePublicSourceAccessRequest excludePublicSourceAccessRequest)
        {
            return MakeRequest<string, ExcludePublicSourceAccessRequest>("Save", ServiceRequestType.Post, excludePublicSourceAccessRequest);
        }

        #endregion
    }
}
