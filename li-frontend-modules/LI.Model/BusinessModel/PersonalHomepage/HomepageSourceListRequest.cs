namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Homepage source list request class
    /// </summary>
    public class HomepageSourceListRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the site identifier.
        /// </summary>
        /// <value>
        /// The site identifier.
        /// </value>
        public int SiteId { get; set; }

    }
}