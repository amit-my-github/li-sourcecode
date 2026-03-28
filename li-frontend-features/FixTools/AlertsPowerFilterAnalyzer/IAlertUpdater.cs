using System.Collections.Generic;

namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Interface for the alert updater.
    /// </summary>
    public interface IAlertUpdater
    {
        /// <summary>
        /// Updates the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="oldFilterQueries">The old filter queries.</param>
        /// <param name="newFilterQueries">The new filter queries.</param>
        void UpdateAlert(int alertId, List<string> oldFilterQueries, List<string> newFilterQueries);
    }
}
