using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.ServiceProxy.General
{
    /// <summary>
    /// Sub site service proxy class
    /// </summary>
    public class SubSiteServiceProxy : ServiceProxyBase, ISubSiteServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubSiteServiceProxy"/> class.
        /// </summary>
        public SubSiteServiceProxy()
        {
            ServiceUrlPrefix = "api/General/SubSite/";
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets all sub sites.
        /// </summary>
        /// <returns>
        /// Returns sub sites
        /// </returns>
        public List<SubSiteInformation> GetAllSubSites()
        {
            return GetRequest<List<SubSiteInformation>>("GetAllSubSites", null);
        }

        #endregion
    }
}
