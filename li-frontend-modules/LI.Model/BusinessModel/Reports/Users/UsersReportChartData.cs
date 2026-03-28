using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Users
{
    /// <summary>
    /// Users report chart data class
    /// </summary>
    public class UsersReportChartData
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
        /// Gets or sets the period.
        /// </summary>
        /// <value>
        /// The period (number of week or month).
        /// </value>
        public string Period { get; set; }

        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the sub site users.
        /// </summary>
        /// <value>
        /// The sub site users.
        /// </value>
        public Dictionary<string, int> SubSiteUsers { get; set; }

        #endregion
    }
}
