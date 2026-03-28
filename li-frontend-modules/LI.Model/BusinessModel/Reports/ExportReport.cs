using LI.Model.BusinessModel.Reports.Search;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Export report class
    /// </summary>
    public class ExportReport
    {
        #region Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportReport"/> class.
        /// </summary>
        public ExportReport()
        {
            ExportData = new List<ExportData>();
            ExportPreviousYearData = new List<ExportData>();
            ExportReportData = new List<ExportData>();
            ExportPreviousYearReportData = new List<ExportData>();
            ExportUniqueUserReportData = new List<ExportData>();
            ExportPreviousYearUniqueUserReportData = new List<ExportData>();
            ExportUniqueUserData = new List<ExportData>();
            ExportPreviousYearUniqueUserData = new List<ExportData>();
            SearchData = new List<SearchData>();
            ExportChartData = new List<ChartData>();
            PreviousYearExportChartData = new List<ChartData>();
            ExportSegmentChartData = new List<SegmentChartData>();

        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the export data.
        /// </summary>
        /// <value>
        /// The export data.
        /// </value>
        public ICollection<ExportData> ExportData { get; private set; }

        /// <summary>
        /// Gets the export previous year data.
        /// </summary>
        /// <value>
        /// The export previous year data.
        /// </value>
        public ICollection<ExportData> ExportPreviousYearData { get; private set; }

        /// <summary>
        /// Gets the export report data.
        /// </summary>
        /// <value>
        /// The export report data.
        /// </value>
        public ICollection<ExportData> ExportReportData { get; private set; }

        /// <summary>
        /// Gets the export previous year data.
        /// </summary>
        /// <value>
        /// The export previous year data.
        /// </value>
        public ICollection<ExportData> ExportPreviousYearReportData { get; private set; }

        /// <summary>
        /// Gets the export unique user report data.
        /// </summary>
        /// <value>
        /// The export unique user report data.
        /// </value>
        public ICollection<ExportData> ExportUniqueUserReportData { get; private set; }

        /// <summary>
        /// Gets the export previous year unique user report data.
        /// </summary>
        /// <value>
        /// The export previous year unique user report data.
        /// </value>
        public ICollection<ExportData> ExportPreviousYearUniqueUserReportData { get; private set; }

        /// <summary>
        /// Gets or sets the export weekly data.
        /// </summary>
        /// <value>
        /// The export weekly data.
        /// </value>
        public ICollection<ExportData> ExportUniqueUserData { get; private set; }

        /// <summary>
        /// Gets the export previous year unique user data.
        /// </summary>
        /// <value>
        /// The export previous year unique user data.
        /// </value>
        public ICollection<ExportData> ExportPreviousYearUniqueUserData { get; private set; }

        /// <summary>
        /// Gets the search data.
        /// </summary>
        /// <value>
        /// The search data.
        /// </value>
        public ICollection<SearchData> SearchData { get; private set; }

        /// <summary>
        /// Gets the previous year export chart data.
        /// </summary>
        /// <value>
        /// The previous year export chart data.
        /// </value>
        public ICollection<ChartData> ExportChartData { get; private set; }

        /// <summary>
        /// Gets the previous year export chart data.
        /// </summary>
        /// <value>
        /// The previous year export chart data.
        /// </value>
        public ICollection<ChartData> PreviousYearExportChartData { get; private set; }

        /// <summary>
        /// Gets the export segment chart data.
        /// </summary>
        /// <value>
        /// The export segment chart data.
        /// </value>
        public ICollection<SegmentChartData> ExportSegmentChartData { get; private set; }

        #endregion
    }
}
