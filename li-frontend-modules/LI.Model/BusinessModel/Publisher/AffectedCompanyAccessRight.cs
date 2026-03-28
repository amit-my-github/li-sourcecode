namespace LI.Model.BusinessModel.Publisher
{
    /// <summary>
    /// Affected company access right class
    /// </summary>
    public class AffectedCompanyAccessRight
    {
        /// <summary>
        /// Gets or sets the company.
        /// </summary>
        /// <value>
        /// The company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the pub title.
        /// </summary>
        /// <value>
        /// The pub title.
        /// </value>
        public string PubTitle { get; set; }

        /// <summary>
        /// Gets or sets the access code.
        /// </summary>
        /// <value>
        /// The access code.
        /// </value>
        public string AccessCode { get; set; }

        /// <summary>
        /// Gets or sets the access code identifier.
        /// </summary>
        /// <value>
        /// The access code identifier.
        /// </value>
        public int AccessCodeId { get; set; }

        /// <summary>
        /// Gets or sets the publisher identifier.
        /// </summary>
        /// <value>
        /// The publisher identifier.
        /// </value>
        public int PublisherId { get; set; }

        /// <summary>
        /// Gets or sets the site identifier.
        /// </summary>
        /// <value>
        /// The site identifier.
        /// </value>
        public int SiteId { get; set; }

        /// <summary>
        /// Gets or sets the comp identifier.
        /// </summary>
        /// <value>
        /// The comp identifier.
        /// </value>
        public int CompId { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the name of the site.
        /// </summary>
        /// <value>
        /// The name of the site.
        /// </value>
        public string SiteName { get; set; }
    }
}
