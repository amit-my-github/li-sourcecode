using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Library report data class.
    /// </summary>
    public class LibraryReportData
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryReportData"/> class.
        /// </summary>
        public LibraryReportData()
        {
            PreviousYearChartData = new List<ChartData>();
            Years = new List<string>();
            Charts = new List<ChartData>();
        }

        #endregion

        /// <summary>
        /// Gets or sets the charts.
        /// </summary>
        /// <value>
        /// The charts.
        /// </value>
        public ICollection<ChartData> Charts { get; private set; }

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public ICollection<ChartData> PreviousYearChartData { get; private set; }

        /// <summary>
        /// Gets or sets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; private set; }
    }
}