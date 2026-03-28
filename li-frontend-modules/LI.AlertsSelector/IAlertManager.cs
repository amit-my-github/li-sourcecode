using System;
using System.Collections.Generic;
namespace LI.AlertsSelector
{
    /// <summary>
    /// Interface for the i alert manager.
    /// </summary>
    public interface IAlertManager
    {
        /// <summary>
        /// Get all alerts from db that need to processed.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userIds">The user ids.</param>
        /// <param name="commandLineLastCheckDate">The command line last check date.</param>
        /// <param name="isIntradayRun">if set to <c>true</c> is intraday run.</param>
        void Process(List<int> alertIds, List<int> userIds, DateTime? commandLineLastCheckDate, bool isIntradayRun);
    }
}