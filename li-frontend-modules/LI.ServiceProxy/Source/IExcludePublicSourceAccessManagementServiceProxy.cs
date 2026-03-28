using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Source;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Interface for the for exclude public source management service proxy.
    /// </summary>
    public interface IExcludePublicSourceAccessManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the exclude public sources accesses.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Returns excluded public source accesses.</returns>
        ICollection<ExcludePublicSourceAccess> GetExcludePublicSourcesAccesses(int companyId, int subSiteId, int? profileId);

        /// <summary>
        /// Gets the sub site access by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns subsite access list by companyid</returns>
        ICollection<SubSiteInformation> GetSubSiteAccessByCompanyId(int companyId);

        /// <summary>
        /// Gets the access rights profile for public sources.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>Returns access rights profile for public sources.</returns>
        ICollection<AccessRightProfile> GetAccessRightsProfileForPublicSources(int subSiteId);

        /// <summary>
        /// Saves the specified exclude public source access request.
        /// </summary>
        /// <param name="excludePublicSourceAccessRequest">The exclude public source access request.</param>
        /// <returns>Returns status of operation.</returns>
        string Save(ExcludePublicSourceAccessRequest excludePublicSourceAccessRequest);

        #endregion
    }
}
