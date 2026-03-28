using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Publisher;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Company
{
    /// <summary>
    /// Publisher contract management controller class
    /// </summary>
    /// <seealso cref="ApiController" />
    public class PublisherContractManagementController : BaseApiController
    {
        /// <summary>
        /// Gets the contract.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetContract(int id, int subSiteId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (subSiteId <= 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(subSiteId)));
                }
                if (id > 0)
                {
                    var publisherContractProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherContractProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = publisherContractProvider.GetContract(id, subSiteId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Save(SavePublisherContractRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherContractManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherContractManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = publisherContractManagement.Save(requestData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Exports the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Export(PublisherContractReportRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var publisherContractReport = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherContractReportProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = publisherContractReport.Export(requestData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
    }
}