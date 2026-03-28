using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Export report data class.
    /// </summary>
    public class ExportReportData
    {
        /// <summary>
        /// Gets or sets the weekly data.
        /// </summary>
        /// <value>
        /// The weekly data.
        /// </value>
        public List<ExportData> WeeklyData { get; set; }

        /// <summary>
        /// Gets or sets the quarterly data.
        /// </summary>
        /// <value>
        /// The quaterly data.
        /// </value>
        public List<ExportData> QuarterlyData { get; set; }

        /// <summary>
        /// Gets or sets the monthly data.
        /// </summary>
        /// <value>
        /// The monthly data.
        /// </value>
        public List<ExportData> MonthlyData { get; set; }

        /// <summary>
        /// Gets or sets the yearly data.
        /// </summary>
        /// <value>
        /// The yearly data.
        /// </value>
        public List<ExportData> YearlyData { get; set; }

        /// <summary>
        /// Gets or sets the yearly data.
        /// </summary>
        /// <value>
        /// The yearly data.
        /// </value>
        public List<ExportData> ExportYearlyData { get; set; }

        /// <summary>
        /// Gets or sets the yearly data.
        /// </summary>
        /// <value>
        /// The yearly data.
        /// </value>
        public List<ExportData> ExportYearlyUserData { get; set; }

        /// <summary>
        /// Gets or sets the export quaterly data.
        /// </summary>
        /// <value>
        /// The export quaterly data.
        /// </value>
        public List<ExportData> ExportQuarterlyData { get; set; }

        /// <summary>
        /// Gets or sets the export quaterly data.
        /// </summary>
        /// <value>
        /// The export quaterly data.
        /// </value>
        public List<ExportData> ExportQuarterlyUserData { get; set; }

        /// <summary>
        /// Gets or sets the export monthly data.
        /// </summary>
        /// <value>
        /// The export monthly data.
        /// </value>
        public List<ExportData> ExportMonthlyData { get; set; }

        /// <summary>
        /// Gets or sets the export monthly data.
        /// </summary>
        /// <value>
        /// The export monthly data.
        /// </value>
        public List<ExportData> ExportMonthlyUserData { get; set; }

        /// <summary>
        /// Gets or sets the export weekly data.
        /// </summary>
        /// <value>
        /// The export weekly data.
        /// </value>
        public List<ExportData> ExportWeeklyData { get; set; }

        /// <summary>
        /// Gets or sets the export weekly data.
        /// </summary>
        /// <value>
        /// The export weekly data.
        /// </value>
        public List<ExportData> ExportWeeklyUserData { get; set; }
    }
}
