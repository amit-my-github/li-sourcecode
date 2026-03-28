using LI.Data.Repository.Awareness;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert selector user provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAlertSelectorUserProvider" />
    public class AlertSelectorUserProvider : BusinessBase, IAlertSelectorUserProvider
    {
        #region Member variables

        /// <summary>
        /// The shared alert repository
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertSelectorUserProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        public AlertSelectorUserProvider(string subSiteCode, ISharedAlertRepository sharedAlertRepository)
        {
            _sharedAlertRepository = sharedAlertRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the subscribed shared users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the subscribed shared users.
        /// </returns>
        public ICollection<int> GetSubscribedSharedUsers(int alertId)
        {
            return _sharedAlertRepository.GetSubscribedSharedUsers(alertId);
        }
        
        #endregion

    }
}
