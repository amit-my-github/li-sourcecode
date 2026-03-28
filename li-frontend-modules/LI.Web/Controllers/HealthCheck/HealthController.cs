using LI.Core.IO;
using LI.Web.Core.Configuration;
using LI.Web.Core.HealthCheck;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Controllers.HealthCheck
{
    /// <summary>
    /// Get health controller class
    /// </summary>
    [AllowAnonymous]
    public class HealthController : Controller
    {
        #region Actions

        /// <summary>
        /// Check health for website end point
        /// </summary>
        /// <returns>
        /// Return health status for website end point
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is action method, can't create property")]
        public JsonResult GetStatus()
        {
            var response = GetHealthStatus();
            response.Components = null;
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <returns>
        /// Returns health status of website and its components.
        /// </returns>
        [HttpPost]
        public ActionResult GetStatus(string token)
        {
            if (!string.IsNullOrWhiteSpace(token) && string.Equals(token, AppSettingManager.HealthCheckToken, StringComparison.Ordinal))
            {
                var response = GetHealthStatus();
                return Json(response, JsonRequestBehavior.AllowGet);
            }
            return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the health status.
        /// </summary>
        /// <returns>
        /// Returns health status of each components.
        /// </returns>
        private HealthStatusViewModel GetHealthStatus()
        {
            var components = new IHealthCheck[] { new ApiServiceHealthCheck(), new WcfServiceHealthCheck(), new DocumentTreeServiceHealthCheck(), new SessionStorageHealthCheck() };
            var buildInfoReader = new BuildInfoReader(ObjectFactory.Container.GetInstance<IFileWrapper>());
            var buildInfoParser = new BuildInfoParser(buildInfoReader);
            var healthCheckLogic = new HealthCheckMonitor(components, buildInfoParser);
            return healthCheckLogic.CheckHealth(HttpContext);
        }

        #endregion
    }
}