namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Add homepage template source request class
    /// </summary>
    public class AddHomepageTemplateSourceRequest
    {
        /// <summary>
        /// Gets or sets the homepage template identifier.
        /// </summary>
        /// <value>
        /// The homepage template identifier.
        /// </value>
        public int HomepageTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the title identifier.
        /// </summary>
        /// <value>
        /// The title identifier.
        /// </value>
        public int TitleId { get; set; }

        /// <summary>
        /// Gets or sets the site identifier.
        /// </summary>
        /// <value>
        /// The site identifier.
        /// </value>
        public int SiteId { get; set; }
    }
}
