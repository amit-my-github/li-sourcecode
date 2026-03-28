using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Source;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Source;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Source
{
    /// <summary>
    /// Visited source logger controller class
    /// </summary>
    public class VisitedSourceLoggerController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Logs the usage for visited source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult LogUsageForVisitedSource(VisitedSourceLoggerRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData?.UserId != null && requestData.UserId.Value > 0 && requestData.Sources.HasItem())
                {
                    var visitedSourceLogger = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IVisitedSourceLogger>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    visitedSourceLogger.LogUsageForVisitedSource(requestData);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
