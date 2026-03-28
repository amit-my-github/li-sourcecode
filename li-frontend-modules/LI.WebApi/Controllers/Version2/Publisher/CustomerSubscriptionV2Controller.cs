using System.Diagnostics.CodeAnalysis;
using LI.WebApi.Core.Attributes;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Core.Security;
using LI.WebApi.Implementation.Publisher;
using LI.WebApi.Models.Version2.Publisher;
using StructureMap;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Http.Results;

namespace LI.WebApi.Controllers.Version2.Publisher
{
    /// <summary>
    /// Customer subscription v2 controller class
    /// </summary>
    [RoutePrefix(ApiVersion.Version2 + "/publisher")]
    [DefaultAuthorization]
    public class CustomerSubscriptionV2Controller : BaseApiController
    {
        #region Member variables

        /// <summary>
        /// The customer subscription service
        /// </summary>
        private ICustomerSubscriptionService _customerSubscriptionService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the customer subscription service.
        /// </summary>
        /// <value>
        /// The customer subscription service.
        /// </value>
        public ICustomerSubscriptionService CustomerSubscriptionService
        {
            [ExcludeFromCodeCoverage]
            get
            {
                if (_customerSubscriptionService == null)
                {
                    _customerSubscriptionService = ObjectFactory.Container.GetInstance<ICustomerSubscriptionService>();
                }
                _customerSubscriptionService.Controller = this;
                return _customerSubscriptionService;
            }
            set { _customerSubscriptionService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Provides list of customers which are subscribed for publisher content
        /// </summary>
        /// <returns>
        /// Returns list of customers
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [Route("subscription/customers")]
        [ResponseType(typeof(CustomerSubscriptionResponse))]
        public IHttpActionResult Get()
        {
            var message = CustomerSubscriptionService.IsAuthorized();
            if (!string.IsNullOrWhiteSpace(message))
            {
                return new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, new AuthorizationError { Message = message }));
            }
            return Ok(CustomerSubscriptionService.GetCustomers());
        }

        /// <summary>
        /// Provides list of publication titles which are subscribed by customer.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Publication subscription response
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [Route("subscription/customers/{companyId}")]
        [ResponseType(typeof(PublicationSubscriptionResponse))]
        public IHttpActionResult Get(int companyId)
        {
            var message = CustomerSubscriptionService.IsAuthorized();
            if (!string.IsNullOrWhiteSpace(message))
            {
                return new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, new AuthorizationError { Message = message }));
            }
            return Ok(CustomerSubscriptionService.GetPublicationTitlesByCompanyId(companyId));
        }

        #endregion
    }
}