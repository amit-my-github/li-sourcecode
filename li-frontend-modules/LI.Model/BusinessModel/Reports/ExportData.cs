using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Export data class.
    /// </summary>
    public class ExportData
    {
        /// <summary>
        /// Gets or sets the year.
        /// </summary>
        /// <value>
        /// The year.
        /// </value>
        public int Year { get; set; }

        /// <summary>
        /// Gets or sets the type of the sub.
        /// </summary>
        /// <value>
        /// The type of the sub.
        /// </value>
        public int Subtype { get; set; }

        /// <summary>
        /// Gets or sets the search type identifier.
        /// </summary>
        /// <value>
        /// The search type identifier.
        /// </value>
        public int SearchTypeId { get; set; }

        /// <summary>
        /// Gets or sets the unique users.
        /// </summary>
        /// <value>
        /// The unique users.
        /// </value>
        public double? UniqueUsers { get; set; }

        /// <summary>
        /// Gets or sets the searches total.
        /// </summary>
        /// <value>
        /// The searches total.
        /// </value>
        public int SearchesTotal { get; set; }

        /// <summary>
        /// Gets or sets the type of the report.
        /// </summary>
        /// <value>
        /// The type of the report.
        /// </value>
        public string ReportType { get; set; }

        /// <summary>
        /// Gets or sets the total search types.
        /// </summary>
        /// <value>
        /// The total search types.
        /// </value>
        public Dictionary<string, int> TotalSearchTypes { get; set; }

    }
}
