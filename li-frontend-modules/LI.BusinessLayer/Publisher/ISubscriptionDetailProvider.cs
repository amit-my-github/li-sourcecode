using LI.BusinessLayer.Publisher.Data;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the Subscription Detail Provider.
    /// </summary>
    public interface ISubscriptionDetailProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the kluwer subscription details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>
        /// Returns Subscription information
        /// </returns>
        SubscriptionInformation Provide(int companyId, string customerId);

        /// <summary>
        /// Provides the specified publisher.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns Subscription information
        /// </returns>
        ICollection<SsoSubscriptionDetails> Provide(int companyId, long ssoId);

        #endregion
    }
}
