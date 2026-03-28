using System;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// NPS report chart data class
    /// </summary>
    public class NpsReportChartData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the year.
        /// </summary>
        /// <value>
        /// The year.
        /// </value>
        public string Year { get; set; }

        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        public short Score { get; set; }

        /// <summary>
        /// Gets or sets the name of the driver.
        /// </summary>
        /// <value>
        /// The name of the driver.
        /// </value>
        public string DriverCode { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the type of the usage.
        /// </summary>
        /// <value>
        /// The type of the usage.
        /// </value>
        public string UsageType { get; set; }

        /// <summary>
        /// Gets or sets the campaign date.
        /// </summary>
        /// <value>
        /// The campaign date.
        /// </value>
        public DateTime CampaignDate { get; set; }

        #endregion
    }
}