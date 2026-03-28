using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.ServiceProxy.General
{
    /// <summary>
    /// Interface for the i sub site service proxy.
    /// </summary>
    public interface ISubSiteServiceProxy : IServiceProxyBase
    {
        #region Methods
        
        /// <summary>
        /// Gets all sub sites.
        /// </summary>
        /// <returns>
        /// Returns sub sites
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        List<SubSiteInformation> GetAllSubSites();

        #endregion
    }
}
