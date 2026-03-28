namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// VisitReportExportData class.
    /// </summary>
    public class VisitReportExportData
    {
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
        /// Gets or sets the total view count.
        /// </summary>
        /// <value>
        /// The total view count.
        /// </value>
        public int TotalViewCount { get; set; }

        /// <summary>
        /// Gets or sets the unique user view count.
        /// </summary>
        /// <value>
        /// The unique user view count.
        /// </value>
        public int UniqueUserViewCount { get; set; }

        /// <summary>
        /// Gets or sets the name of the segment.
        /// </summary>
        /// <value>
        /// The name of the segment.
        /// </value>
        public string SegmentName { get; set; }
    }
}
