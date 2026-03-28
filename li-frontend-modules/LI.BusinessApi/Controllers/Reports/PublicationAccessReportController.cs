using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Report.PublicationAccess;
using LI.Model.BusinessModel.Reports;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Publication access report controller class
    /// </summary>
    public class PublicationAccessReportController : BaseApiController
    {
        /// <summary>
        /// Gets all publishers.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetAllPublishers()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherListProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = publisherProvider.GetAllPublisher();
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetPublisher([FromBody] int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var publisherProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = publisherProvider.GetPublisher(userId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Exports the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Export(PublicationAccessExportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    if (request.UserId > 0)
                    {
                        var publicationAccessReport = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublicationAccessReportExport>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var response = publicationAccessReport.Export(request);
                        return Ok(response);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(request.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

    }
}
