using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Content
{
    /// <summary>
    /// Statistics controller class
    /// </summary>
    public class StatisticsController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the script by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetScriptByName(string name)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(name))
                {
                    var siteStatistics = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISiteStatistics>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var script = siteStatistics.GetSiteStatByName(name);
                    return string.IsNullOrWhiteSpace(script) ? NotFound() : (IHttpActionResult)Ok(script);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(name)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}