using LI.Core.Common.Constants;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using System.Web.Mvc;

namespace LI.Web.Controllers.HealthCheck
{
    /// <summary>
    /// Health check session controller class
    /// </summary>
    [AllowAnonymous]
    public class HealthCheckSessionController : BaseController
    {
        #region Actions

        /// <summary>
        /// Sets the session.
        /// </summary>
        /// <returns>
        /// Return empty result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        public ActionResult SetSession()
        {
            //Set a dummy session. This is required to generate session cookie in http response.
            SessionManager.HealthCheckSessionStorageStatus = HealthCheckStatus.Ok;
            return new EmptyResult();
        }

        #endregion
    }
}