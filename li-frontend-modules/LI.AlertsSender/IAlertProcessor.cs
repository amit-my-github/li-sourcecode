using LI.AlertsSender.Common;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.AlertsSender
{
    /// <summary>
    /// Interface for the  alert processor.
    /// </summary>
    public interface IAlertProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the alert.
        /// </summary>
        /// <param name="isCombined">if set to <c>true</c> [is combined].</param>
        /// <param name="userInfo">The user information.</param>
        /// <param name="alert">The alert.</param>
        /// <returns>
        /// Returns combined alert info
        /// </returns>
        ICollection<CombinedAlertInfo> ProcessAlert(bool isCombined, AppUserDTO userInfo, DataRow alert);

        #endregion
    }
}