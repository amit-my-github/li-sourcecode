namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template awareness list response class
    /// </summary>
    public class HomepageTemplateAwarenessListResponse
    {
        /// <summary>
        /// Gets or sets the homepage template awareness identifier.
        /// </summary>
        /// <value>
        /// The homepage template awareness identifier.
        /// </value>
        public int HomepageTemplateAwarenessId { get; set; }

        /// <summary>
        /// Gets or sets the homepage template identifier.
        /// </summary>
        /// <value>
        /// The homepage template identifier.
        /// </value>
        public int HomepageTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the awareness identifier.
        /// </summary>
        /// <value>
        /// The awareness identifier.
        /// </value>
        public int AwarenessId { get; set; }

        /// <summary>
        /// Gets or sets the type of the awareness.
        /// </summary>
        /// <value>
        /// The type of the awareness.
        /// </value>
        public string AwarenessType { get; set; }

        /// <summary>
        /// Gets or sets the name of the awareness.
        /// </summary>
        /// <value>
        /// The name of the awareness.
        /// </value>
        public string AwarenessName { get; set; }
    }
}
