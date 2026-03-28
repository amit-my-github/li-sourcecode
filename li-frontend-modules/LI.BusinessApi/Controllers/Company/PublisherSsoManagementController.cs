using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Publisher;
using LI.Model.BusinessModel.Company;
using StructureMap;
using System.Globalization;
using System.Web.Http;
using IPublisherSsoManagement = LI.BusinessLayer.Company.IPublisherSsoManagement;
using IPublisherSsoProvider = LI.BusinessLayer.Company.IPublisherSsoProvider;

namespace LI.BusinessApi.Controllers.Company
{
    /// <summary>
    /// Publisher sso management controller class
    /// </summary>
    public class PublisherSsoManagementController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetSso(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    var publisherSsoManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherSsoProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var publisherSso = publisherSsoManagement.GetSso(companyId);
                    return publisherSso != null ? (IHttpActionResult)Ok(publisherSso) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status as success when sso data inserted successfully.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Save(SavePublisherSsoRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var customerSsoManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherSsoManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var status = customerSsoManagement.Save(requestData);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the subscription details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns subscription details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetSubscriptionDetails(int companyId, long ssoId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var subscriptionProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISubscriptionDetailProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var subscriptionDetails = subscriptionProvider.Provide(companyId, ssoId);
                return subscriptionDetails != null ? (IHttpActionResult)Ok(subscriptionDetails) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}