namespace LI.Model.BusinessModel.Reports.ProductOverview
{
    /// <summary>
    /// Product overview report data class.
    /// </summary>
    public class ProductOverviewReportData : IScheduleCriteriaData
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
        /// Gets or sets the sub site.
        /// </summary>
        /// <value>
        /// The sub site.
        /// </value>
        public string SubSite { get; set; }

        /// <summary>
        /// Gets or sets the customer.
        /// </summary>
        /// <value>
        /// The customer.
        /// </value>
        public string Customer { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the secondary title.
        /// </summary>
        /// <value>
        /// The secondary title.
        /// </value>
        public string SecondaryTitle { get; set; }

        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public string Authors { get; set; }

        /// <summary>
        /// Gets or sets the isbn.
        /// </summary>
        /// <value>
        /// The isbn.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public string Isbn { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public string PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the issue year.
        /// </summary>
        /// <value>
        /// The issue year.
        /// </value>
        public string IssueYear { get; set; }

        /// <summary>
        /// Gets or sets the issue number.
        /// </summary>
        /// <value>
        /// The issue number.
        /// </value>
        public string IssueNumber { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        /// <value>
        /// The summary.
        /// </value>
        public string Summary { get; set; }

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
