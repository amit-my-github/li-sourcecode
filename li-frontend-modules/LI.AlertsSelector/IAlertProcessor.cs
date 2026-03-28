using System;
using System.Data;

namespace LI.AlertsSelector
{
    /// <summary>
    /// Interface for the alert processor.
    /// </summary>
    public interface IAlertProcessor
    {

        /// <summary>
        /// Processes the alert.
        /// </summary>
        /// <param name="alert">The alert.</param>
        /// <param name="subSiteItem">The sub site item.</param>
        /// <param name="commandLineLastCheckDate">The command line last check date.</param>
        void ProcessAlert(DataRow alert, Model.BusinessModel.SubSite.SubSiteInformation subSiteItem, DateTime? commandLineLastCheckDate);
    }
}