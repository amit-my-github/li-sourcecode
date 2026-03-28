using LI.WebApi.Core.Common;
using LI.WebApi.Core.Configuration;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Implementation.HealthCheck;
using LI.WebApi.Models.Version2.HealthCheck;
using Microsoft.Owin;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;

namespace LI.WebApi.Controllers.Version2.HealthCheck
{
    /// <summary>
    /// Health version 2 controller class
    /// </summary>
    /// <seealso cref="BaseApiController" />
    [RoutePrefix(ApiVersion.Version2 + "/health")]
    public class HealthV2Controller : BaseApiController
    {
        #region Member variables

        /// <summary>
        /// The ms owin context
        /// </summary>
        private const string MsOwinContext = "MS_OwinContext";

        /// <summary>
        /// The health service
        /// </summary>
        private IHealthService _healthService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the health service.
        /// </summary>
        /// <value>
        /// The health service.
        /// </value>
        public IHealthService HealthService
        {
            [ExcludeFromCodeCoverage]
            get
            {
                if (_healthService == null)
                {
                    _healthService = ObjectFactory.Container.GetInstance<IHealthService>();
                }
                _healthService.Controller = this;
                return _healthService;
            }
            set { _healthService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Check health status of website.
        /// </summary>
        /// <returns>
        /// Return health status response for website end point.
        /// </returns>
        [Route("getstatus")]
        [ResponseType(typeof(HealthStatusResponse))]
        [HttpGet]
        public IHttpActionResult GetStatus()
        {
            var response = HealthService.GetHealthStatus((OwinContext)Request.Properties[MsOwinContext]);
            response.Components.Clear();
            return Ok(response);
        }

        /// <summary>
        /// Check health status of website.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <returns>
        /// Returns health status response of website and its components.
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [HttpPost]
        [Route("getstatus")]
        [ResponseType(typeof(HealthStatusResponse))]
        public IHttpActionResult GetStatus([FromBody]string token)
        {
            if (!string.Equals(token, AppSettingManager.HealthCheckToken, StringComparison.Ordinal))
            {
                return Unauthorized(new List<System.Net.Http.Headers.AuthenticationHeaderValue>());
            }
            var response = HealthService.GetHealthStatus((OwinContext)Request.Properties[MsOwinContext]);
            return Ok(response);
        }

        #endregion
    }
}