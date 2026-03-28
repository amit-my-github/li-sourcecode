using LI.Model.BusinessModel.Publisher;

namespace LI.ServiceProxy.Publisher
{
    /// <summary>
    /// Interface for the customer subscription service proxy.
    /// </summary>
    public interface ICustomerSubscriptionServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified user identifier is authorized.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="clientIpAddress">The client ip address.</param>
        /// <returns>
        /// Returns validation status.
        /// </returns>
        string IsAuthorized(int userId, string clientIpAddress);

        /// <summary>
        /// Gets the customers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns customers.
        /// </returns>
        CustomerSubscriptionResponse GetCustomers(int userId);

        /// <summary>
        /// Gets the publication titles by company identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns publication titles.
        /// </returns>
        PublicationSubscriptionResponse GetPublicationTitlesByCompanyId(int userId, int companyId);

        #endregion
    }
}
