using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Net;
using LI.Resources.Localization;
using LI.ServiceProxy;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Publisher;
using LI.WebApi.Core.Extensions;
using LI.WebApi.Models.Version2.Publisher;
using System;
using System.Linq;

namespace LI.WebApi.Implementation.Publisher
{
    /// <summary>
    /// Customer subscription service class
    /// </summary>
    public class CustomerSubscriptionService : ImplementationBase, ICustomerSubscriptionService
    {
        #region Member variables

        /// <summary>
        /// The customer subscription service proxy
        /// </summary>
        private readonly ICustomerSubscriptionServiceProxy _customerSubscriptionServiceProxy;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerSubscriptionService"/> class.
        /// </summary>
        /// <param name="customerSubscriptionServiceProxy">The customer subscription service proxy.</param>
        public CustomerSubscriptionService(ICustomerSubscriptionServiceProxy customerSubscriptionServiceProxy)
        {
            _customerSubscriptionServiceProxy = customerSubscriptionServiceProxy;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the customer subscription service proxy.
        /// </summary>
        /// <value>
        /// The customer subscription service proxy.
        /// </value>
        public ICustomerSubscriptionServiceProxy CustomerSubscriptionServiceProxy
        {
            get
            {
                _customerSubscriptionServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _customerSubscriptionServiceProxy.SetParameter(new ServiceProxyParameter {UiCultureCode = Controller.CultureCode});
                return _customerSubscriptionServiceProxy;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether this instance is authorized.
        /// </summary>
        /// <returns>
        /// Returns validation status.
        /// </returns>
        public string IsAuthorized()
        {
            var clientIpAddresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Controller.Request.GetServerVariable(ServerVariables.HttpXForwardedForServerVariable), Controller.Request.GetServerVariable(ServerVariables.RemoteAddressServerVariable)), Controller.Request.GetUserHostAddress());
            var status = CustomerSubscriptionServiceProxy.IsAuthorized(Controller.UserId, clientIpAddresses != null && clientIpAddresses.Count > 0 ? clientIpAddresses.First() : string.Empty);
            var message = string.Empty;
            if (string.Equals(status, ResponseStatus.UnauthorizedIpAddress, StringComparison.OrdinalIgnoreCase))
            {
                message = TextResourceManager.GetResource(TextResourceKeys.UnauthorizedIpAddressMessage, Controller.CultureCode);
            }
            else if (string.Equals(status, ResponseStatus.NoAccessOnPublicationSubscriptionInformation, StringComparison.OrdinalIgnoreCase))
            {
                message = TextResourceManager.GetResource(TextResourceKeys.PublisherSubscriptionAccessDeniedMessage, Controller.CultureCode);
            }
            return message;
        }

        /// <summary>
        /// Gets the customers.
        /// </summary>
        /// <returns>
        /// Returns customers.
        /// </returns>
        public CustomerSubscriptionResponse GetCustomers()
        {
            var customers = CustomerSubscriptionServiceProxy.GetCustomers(Controller.UserId);
            return Mapper.Map<Model.BusinessModel.Publisher.CustomerSubscriptionResponse, CustomerSubscriptionResponse>(customers);
        }

        /// <summary>
        /// Gets the publication titles by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns publication titles.
        /// </returns>
        public PublicationSubscriptionResponse GetPublicationTitlesByCompanyId(int companyId)
        {
            var response = new PublicationSubscriptionResponse();
            if (Controller.UserId > 0 && companyId > 0)
            {
                var publicationTitles = CustomerSubscriptionServiceProxy.GetPublicationTitlesByCompanyId(Controller.UserId, companyId);
                response = Mapper.Map<Model.BusinessModel.Publisher.PublicationSubscriptionResponse, PublicationSubscriptionResponse>(publicationTitles);
            }
            return response;
        }

        #endregion
    }
}