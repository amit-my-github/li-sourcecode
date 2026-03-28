namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{ 
    /// <summary>
    /// Homepage RSS feed request class
    /// </summary>
    public class HomepageRssFeedTemplateRequest
    {

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? HomepageTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the feed URL.
        /// </summary>
        /// <value>
        /// The feed URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string FeedUrl { get; set; }

        /// <summary>
        /// Gets or sets the maximum feed.
        /// </summary>
        /// <value>
        /// The maximum feed.
        /// </value>
        public int MaxFeed { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
    }
}
