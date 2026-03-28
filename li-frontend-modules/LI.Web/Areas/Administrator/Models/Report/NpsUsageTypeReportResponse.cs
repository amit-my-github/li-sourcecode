using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// NPS usage type report response class
    /// </summary>
    public class NpsUsageTypeReportResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsUsageTypeReportResponse"/> class.
        /// </summary>
        public NpsUsageTypeReportResponse()
        {
            PreviousYearNpsUsageType = new List<NpsReportChartData>();
            NpsUsageType = new List<NpsReportChartData>();
            UsageTypes = new List<string>();
            Years = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the type of the previous year NPS usage.
        /// </summary>
        /// <value>
        /// The type of the previous year NPS usage.
        /// </value>
        public ICollection<NpsReportChartData> PreviousYearNpsUsageType { get; private set; }

        /// <summary>
        /// Gets the type of the NPS usage.
        /// </summary>
        /// <value>
        /// The type of the NPS usage.
        /// </value>
        public ICollection<NpsReportChartData> NpsUsageType { get; private set; }

        /// <summary>
        /// Gets or sets the usage types.
        /// </summary>
        /// <value>
        /// The usage types.
        /// </value>
        public ICollection<string> UsageTypes { get; private set; }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<string> Years { get; private set; }

        #endregion
    }
}