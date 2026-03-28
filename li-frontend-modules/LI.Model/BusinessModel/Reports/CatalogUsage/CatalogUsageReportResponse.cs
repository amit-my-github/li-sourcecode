using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.CatalogUsage
{
    /// <summary>
    /// Catalog usage report response class
    /// </summary>
    public class CatalogUsageReportResponse
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogUsageReportResponse"/> class.
        /// </summary>
        public CatalogUsageReportResponse()
        {
            PreviousYearChartData = new List<ChartData>();
            Years = new List<string>();
            Charts = new List<ChartData>();
        }

        #endregion

        #region Properties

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

        #endregion
    }
}
