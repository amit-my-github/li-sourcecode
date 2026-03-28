using LI.AlertsSender.Common;
using System.Collections.Generic;

namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Interface for the combined alert process.
    /// </summary>
    public interface ICombinedEmailProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the combined alert.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="combineAlertMails">The combine alert mails.</param>
        void ProcessCombinedAlert(int userId, List<CombinedAlertInfo> combineAlertMails);

        #endregion
    }
}