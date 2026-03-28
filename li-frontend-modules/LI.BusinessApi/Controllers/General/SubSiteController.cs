using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer.SubSite;
using StructureMap;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.General
{
    /// <summary>
    /// Sub site controller class
    /// </summary>
    public class SubSiteController : BaseApiController
    {
        #region Methods
        
        /// <summary>
        /// Gets all sub sites.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetAllSubSites()
        {
            var subSiteInformation = ObjectFactory.Container.GetInstance<ISubSiteInformation>();
            var subSites = subSiteInformation.GetAllSubSites();
            return subSites != null ? (IHttpActionResult)Ok(subSites) : NotFound();
        }

        #endregion
    }
}
