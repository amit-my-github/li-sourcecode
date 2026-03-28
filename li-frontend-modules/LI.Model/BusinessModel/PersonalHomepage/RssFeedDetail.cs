namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Rss feed detail class
    /// </summary>
    public class RssFeedDetail
    {
        #region Properties

        /// <summary>
        /// Gets or sets the feed URL.
        /// </summary>
        /// <value>
        /// The feed URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string FeedUrl { get; set; }

        /// <summary>
        /// Gets or sets the maximum feeds.
        /// </summary>
        /// <value>
        /// The maximum feeds.
        /// </value>
        public int MaxFeeds { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        #endregion
    }
}