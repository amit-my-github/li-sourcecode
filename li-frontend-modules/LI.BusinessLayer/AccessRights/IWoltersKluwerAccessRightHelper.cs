using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Publisher.Data;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Wolters kluwer access rights helper
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
    public interface IWoltersKluwerAccessRightHelper : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Determines whether is bach job active.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if is bach job active; otherwise, <c>false</c>.
        /// </returns>
        bool IsBachJobActive();

        /// <summary>
        /// Gets the subscription.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>return subscription information</returns>
        SubscriptionInformation GetSubscription(int companyId, string customerId);

        /// <summary>
        /// Logs the access code rights change.
        /// </summary>
        /// <param name="applicationUsageLog">The application usage log.</param>
        void LogAccessCodeRightsChange(ApplicationUsageLog applicationUsageLog);

        /// <summary>
        /// Expires the access code caches.
        /// </summary>
        void ExpireAccessCodeCaches();

        /// <summary>
        /// Accesses the code cache for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void ExpireAccessCodeByCompany(int companyId);

        #endregion
    }
}