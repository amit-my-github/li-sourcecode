using LI.Data.Repository.Awareness;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert sender alert provider class
    /// </summary>
    public class AlertSenderAlertProvider : BusinessBase, IAlertSenderAlertProvider
    {
        #region Member variables

        /// <summary>
        /// The awareness sent repository
        /// </summary>
        private readonly IAwarenessSentRepository _awarenessSentRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertSenderAlertProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        public AlertSenderAlertProvider(string subSiteCode, IAwarenessSentRepository awarenessSentRepository)
        {
            _awarenessSentRepository = awarenessSentRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the awareness ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns alert identifier for sender process.
        /// </returns>
        public ICollection<int> GetAwarenessIds(int userId, ICollection<int> alertIds)
        {
            var alerts = new List<int>();
            var awarenessSentDetails = _awarenessSentRepository.GetUnsentAlerts(new List<int> { userId }, alertIds);
            if (awarenessSentDetails != null && awarenessSentDetails.Count > 0)
            {
                alerts.AddRange(awarenessSentDetails.Select(x => x.AlertId).Distinct());
            }
            return alerts;
        }
        
        #endregion
    }
}