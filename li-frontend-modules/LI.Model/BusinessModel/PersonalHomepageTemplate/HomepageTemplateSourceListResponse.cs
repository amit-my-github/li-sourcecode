namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template source list response class
    /// </summary>
    public class HomepageTemplateSourceListResponse
    {
        /// <summary>
        /// Gets or sets the title identifier.
        /// </summary>
        /// <value>
        /// The title identifier.
        /// </value>
        public int TitleId { get; set; }

        /// <summary>
        /// Gets or sets the name of the source.
        /// </summary>
        /// <value>
        /// The name of the source.
        /// </value>
        public string SourceName { get; set; }

        /// <summary>
        /// Gets or sets the site identifier.
        /// </summary>
        /// <value>
        /// The site identifier.
        /// </value>
        public int SiteId { get; set; }

        /// <summary>
        /// Gets or sets the site code.
        /// </summary>
        /// <value>
        /// The site code.
        /// </value>
        public string SiteCode { get; set; }

        /// <summary>
        /// Gets or sets the homepage template source identifier.
        /// </summary>
        /// <value>
        /// The homepage template source identifier.
        /// </value>
        public int HomepageTemplateSourceId { get; set; }
    }
}
