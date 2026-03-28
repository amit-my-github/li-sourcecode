using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Publisher;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Publisher
{
    /// <summary>
    /// Customer subscription controller class
    /// </summary>
    public class CustomerSubscriptionController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified user identifier is authorized.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="clientIpAddress">The client ip address.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult IsAuthorized(int userId, string clientIpAddress)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
                }
                else
                {
                    var customerSubscription = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomerSubscription>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = customerSubscription.IsAuthorized(userId, clientIpAddress);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the customers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetCustomers(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
                }
                else
                {
                    var customerSubscription = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomerSubscription>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = customerSubscription.GetCustomers(userId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the publication titles by company identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetPublicationTitlesByCompanyId(int userId, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
                }
                else if (companyId < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                else
                {
                    var customerSubscription = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomerSubscription>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = customerSubscription.GetPublicationTitlesByCompanyId(userId, companyId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
