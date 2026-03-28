using LI.AlertsSender.Common;
using System.Collections.Generic;

namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Interface for the email constructor.
    /// </summary>
    public interface ICombinedEmailGenerator
    {
        #region Methods

        /// <summary>
        /// Constructs the combined email.
        /// </summary>
        /// <param name="combinedAlerts">The combined alerts.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns consolidate html for combined user preferences
        /// </returns>
        Dictionary<string, string> ConstructCombinedEmail(CombinedAlertsDetails combinedAlerts, string uiCultureCode);

        #endregion
    }
}