using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Alert
{
    /// <summary>
    /// Report response class
    /// </summary>
    public class ReportResponse
    {
        /// <summary>
        /// Gets or sets the alerts.
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        public List<AlertReport> Alerts { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>
        /// The error message.
        /// </value>
        public string ErrorMessage { get; set; }
    }
}
