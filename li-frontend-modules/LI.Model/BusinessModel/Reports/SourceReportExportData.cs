namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Source report export data class
    /// </summary>
    public class SourceReportExportData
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
        /// Gets or sets the publisher and publication title.
        /// </summary>
        /// <value>
        /// The publisher and publication title.
        /// </value>
      public string PublisherAndPublicationTitle { get; set; }
    }
}