namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// Product overview report data
    /// </summary>
    public class ProductOverviewReportData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name of the publication.
        /// </summary>
        /// <value>
        /// The name of the publication.
        /// </value>
        public string PublicationName { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the type of the access.
        /// </summary>
        /// <value>
        /// The type of the access.
        /// </value>
        public string AccessType { get; set; }

        /// <summary>
        /// Gets or sets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        public string SourceType { get; set; }

        /// <summary>
        /// Gets or sets the law area.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        public string LawArea { get; set; }

        /// <summary>
        /// Gets or sets the perma link.
        /// </summary>
        /// <value>
        /// The perma link.
        /// </value>
        public string Permalink { get; set; }

        #endregion
    }
}