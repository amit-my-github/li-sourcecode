using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Publisher
{
    /// <summary>
    /// Customer subscription service proxy class
    /// </summary>
    public class CustomerSubscriptionServiceProxy : ServiceProxyBase, ICustomerSubscriptionServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerSubscriptionServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public CustomerSubscriptionServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Publisher/CustomerSubscription";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified user identifier is authorized.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="clientIpAddress">The client ip address.</param>
        /// <returns>
        /// Returns validation status.
        /// </returns>
        public string IsAuthorized(int userId, string clientIpAddress)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"clientIpAddress", clientIpAddress},
                };
            return GetRequest<string>("IsAuthorized", queryParam);
        }

        /// <summary>
        /// Gets the customers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns customers.
        /// </returns>
        public CustomerSubscriptionResponse GetCustomers(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<CustomerSubscriptionResponse>("GetCustomers", queryParam);
        }

        /// <summary>
        /// Gets the publication titles by company identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns publication titles.
        /// </returns>
        public PublicationSubscriptionResponse GetPublicationTitlesByCompanyId(int userId, int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<PublicationSubscriptionResponse>("GetPublicationTitlesByCompanyId", queryParam);
        }

        #endregion
    }
}
