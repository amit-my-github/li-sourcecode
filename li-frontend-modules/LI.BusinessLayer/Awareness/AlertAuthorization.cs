using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert authorization class.
    /// </summary>
    public class AlertAuthorization : BusinessBase, IAlertAuthorization
    {
        #region Member variables

        /// <summary>
        /// The _alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AlertAuthorization class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertRepository">The alert repository.</param>
        public AlertAuthorization(string subSiteCode, IAlertRepository alertRepository)
        {
            _alertRepository = alertRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Authorizes the alert access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="awarenessItems">The awareness items.</param>
        /// <param name="alertAuthorizationMode">The alert authorization mode.</param>
        /// <returns>
        /// Returns authorization status
        /// </returns>
        public bool AuthorizeAlertAccess(int userId, ICollection<int> awarenessItems, AlertAuthorizationMode alertAuthorizationMode)
        {
            _alertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var accessibleAlerts = _alertRepository.GetAccessibleAlerts(userId, awarenessItems, alertAuthorizationMode);
            if (accessibleAlerts.HasData())
            {
                var distinctIds = accessibleAlerts.Tables[0].AsEnumerable().Select(itm => itm.Field<int>("AlertId"));
                return awarenessItems.Distinct().Count() == distinctIds.Distinct().Count();
            }
            return false;
        }

        #endregion
    }
}
