using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report.UserSatisfactionScore;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// User satisfaction score report controller class
    /// </summary>
    public class UserSatisfactionScoreReportController : BaseApiController
    {
        /// <summary>
        /// Get chart data.
        /// </summary>
        /// <param name="request">The user satisfaction score report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetChartData(Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreReportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var userSatisfactionScoreReportDataProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserSatisfactionScoreReportDataProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userSatisfactionScoreReportDataProvider.GetChartData(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendReportData(Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreReportRequest request) 
        { 
            if(!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if(request != null)
                {
                    var userSatisfactionScoreReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserSatisfactionScoreReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    userSatisfactionScoreReportSender.ExportUserSatisfactionScoreReport(request);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
    }
}
