using LI.Core.Common.Enums;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert authorization class.
    /// </summary>
    public interface IAlertAuthorization : IBusinessBase
    {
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
        bool AuthorizeAlertAccess(int userId, ICollection<int> awarenessItems, AlertAuthorizationMode alertAuthorizationMode);
        
        #endregion
    }
}
