using System;

namespace LI.Model.BusinessModel.Nps
{
    /// <summary>
    /// Date period class
    /// </summary>
    public class DatePeriod
    {
        #region Properties

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets the year.
        /// </summary>
        /// <value>
        /// The year.
        /// </value>
        public int Year => StartDate.Year;

        /// <summary>
        /// Gets or sets the quarter.
        /// </summary>
        /// <value>
        /// The quarter.
        /// </value>
        public int Quarter => Core.Globalization.Calendar.GetQuarter(StartDate.Month);

        /// <summary>
        /// Gets or sets the month.
        /// </summary>
        /// <value>
        /// The month.
        /// </value>
        public int Month => StartDate.Month;

        /// <summary>
        /// Gets or sets the display report period.
        /// </summary>
        /// <value>
        /// The display report period.
        /// </value>
        public string DisplayReportPeriod { get; set; }

        #endregion
    }
}
