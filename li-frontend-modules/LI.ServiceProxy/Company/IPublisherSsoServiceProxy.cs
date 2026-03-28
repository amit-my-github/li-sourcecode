using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    ///  publisher sso management service proxy class
    /// </summary>
    public interface IPublisherSsoServiceProxy : IServiceProxyBase
    {
        #region Methods
        
        /// <summary>
        /// Gets the sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Publisher sso response
        /// </returns>
        ICollection<PublisherSsoResponse> GetSso(int companyId);

        /// <summary>
        /// Saves the specified save publisher sso request.
        /// </summary>
        /// <param name="savePublisherSsoRequest">The save publisher sso request.</param>
        /// <returns>
        /// Returns Publisher sso response
        /// </returns>
        string Save(SavePublisherSsoRequest savePublisherSsoRequest);

        /// <summary>
        /// Gets the subscription details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns subscription details.
        /// </returns>
        ICollection<SsoSubscriptionDetails> GetSubscriptionDetails(int companyId, long ssoId);

        #endregion
    }
}
