using System.Collections.Generic;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    /// Visit report export request class.
    /// </summary>
    public class VisitReportExportRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the total view count.
        /// </summary>
        /// <value>
        /// The total view count.
        /// </value>
        public int TotalViewCount { get; set; }

        /// <summary>
        /// Gets or sets the total user view count.
        /// </summary>
        /// <value>
        /// The total user view count.
        /// </value>
        public int TotalUserViewCount { get; set; }

        /// <summary>
        /// Gets or sets the match key.
        /// </summary>
        /// <value>
        /// The match key.
        /// </value>
        public string MatchKey { get; set; }

        /// <summary>
        /// Gets or sets the parent pivot data.
        /// </summary>
        /// <value>
        /// The parent pivot data.
        /// </value>
        public IReadOnlyDictionary<string, string> ParentPivotData { get; set; }

        /// <summary>
        /// The export data
        /// </summary>
        public ExportRequest ExportData { get; set; }

        #endregion
    }
}