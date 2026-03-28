using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Logging;
using StructureMap;
using System.Globalization;
using System.Web.Http;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessApi.Controllers.Logging
{
    /// <summary>
    /// Log controller class
    /// </summary>
    public class LogController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Log user security.
        /// </summary>
        /// <param name="securityLogRequest">The security log request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult LogSecurityEvent(SecurityLogRequest securityLogRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (securityLogRequest != null)
                {
                    var logger = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILogger>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    logger.LogSecurity(securityLogRequest);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(securityLogRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Log application usage.
        /// </summary>
        /// <param name="appUsageLogRequest">The application usage log request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult LogAppUsageEvent(AppUsageLogRequest appUsageLogRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (appUsageLogRequest != null)
                {
                    var logger = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILogger>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    logger.LogApplicationUsage(appUsageLogRequest);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(appUsageLogRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
        
        #endregion
    }
}